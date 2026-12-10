using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace DrakiaXYZ.LootRadius.Helpers
{
    /**
     * The "Nearby Items" stash shown on the right side of the in-raid inventory.
     *
     * The grid is the game's own ReferenceGrid: it only points at items that still belong to the loot lying in the world, so filling
     * or clearing it never changes an item's address. Items the player drops into it do need an address; ReferenceCollectionPatches adds that.
     */
    internal static class NearbyLoot
    {
        public const string GRIDID = "67e0b18aeef9ae200b0495f0";
        public const string GRIDNAME = "lootRadiusGrid";

        private sealed class Opening
        {
            public ItemsPanel Panel;
            public Il2CppSystem.Threading.Tasks.Task Shown;
            public ItemContext SourceContext;
            public InventoryController Inventory;
            public ItemsPanel.EItemsTab Tab;
            public SortingTable SortingTable;
        }

        private static GameWorld _world;
        private static Stash _stash;
        private static ReferenceGrid _grid;
        private static Opening _opening;
        private static ItemsPanel _openPanel;
        private static Il2CppReferenceArray<GridView> _gridViews;

        // The delegates are kept so they can be unsubscribed again: the game compares the native object, not the C# method
        private static readonly List<(IItemOwner Owner, Il2CppSystem.Action<RemoveItemEventArgs> Handler)> _watched = new();

        public static bool IsOurs(EFT.InventoryLogic.Grid grid) => _grid != null && Il2.Same(_grid, grid);

        // ---- raid start ----

        public static void OnRaidStarted(GameWorld world)
        {
            _world = world;
            _stash = null;
            _grid = null;
            _opening = null;
            _openPanel = null;
            _gridViews = null;
            _watched.Clear();

            foreach (IPlayer player in world.RegisteredPlayers.ToManagedList())
            {
                if (player.IsAI) continue;

                // The stash ID is generated from the profile ID, so it's constant, but doesn't collide with BSG's uses
                MongoID stashId = GetProfileStashId(player.ProfileId);
                Stash stash = Singleton<ItemFactory>.Instance.CreateFakeStash(stashId.ToIl2CppNullable());
                var grid = new ReferenceGrid(GRIDNAME, 10, 10, true, false, new Il2CppReferenceArray<ItemFilter>(0), stash, true);
                stash.Grids[0] = grid;

                var itemController = new ItemController(stash, GRIDID, "Nearby Items", false, EOwnerType.Profile);
                world.ItemOwners.Add(itemController.Cast<IItemOwner>(), new GameWorld.ItemOwnerWorldData());

                if (player.ProfileId == GamePlayerOwner.MyPlayer.ProfileId)
                {
                    _stash = stash;
                    _grid = grid;
                }
            }
        }

        private static string GetProfileStashId(string profileId) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(profileId))).Substring(0, 24).ToLowerInvariant();

        // ---- panel ----

        public static void OnPanelShow(ItemsPanel panel, Il2CppSystem.Threading.Tasks.Task shown, ItemContext sourceContext, InventoryController inventory, ItemsPanel.EItemsTab tab, SortingTable sortingTable)
        {
            if (_stash == null || !Singleton<GameWorld>.Instantiated || !Il2.Same(_world, Singleton<GameWorld>.Instance)) return;
            if (_openPanel is not null) Close();

            // The panel builds itself over several frames; Update opens ours once it is done
            _opening = new Opening { Panel = panel, Shown = shown, SourceContext = sourceContext, Inventory = inventory, Tab = tab, SortingTable = sortingTable };
        }

        public static void Update()
        {
            if (_opening != null)
            {
                Opening opening = _opening;
                if (opening.Panel == null || opening.Panel._wasClosed) _opening = null;
                else if (opening.Shown.IsCompleted)
                {
                    _opening = null;
                    Open(opening);
                }
            }
            else if (_openPanel is not null && (_openPanel == null || _openPanel._wasClosed)) Close();
        }

        private static void Open(Opening opening)
        {
            _openPanel = opening.Panel;
            LayerMask interactive = 1 << LayerMask.NameToLayer("Interactive");
            Vector3 playerPosition = _world.MainPlayer.Position;

            // First find any items directly near the player's feet, to allow them to loot things like items slightly under the floor
            AddAllowedItems(Physics.OverlapSphere(playerPosition, 0.35f, interactive), true);

            // Then collect items around the player body, based on the loot radius
            playerPosition += Vector3.up * 0.5f;
            AddAllowedItems(Physics.OverlapSphere(playerPosition, Settings.LootRadius.Value, interactive), false);

            // Loot picked up off the ground is already "searched", so the panel gets full availability
            SimpleStashPanel stashPanel = opening.Panel._simpleStashPanel;
            stashPanel.Show(
                _stash,
                opening.Inventory,
                opening.SourceContext.CreateChild(_stash),
                opening.SortingTable,
                SimpleStashPanel.EStashSearchAvailability.All,
                opening.Inventory,
                opening.Tab);
            opening.Panel.UI.AddDisposable(stashPanel.Cast<Il2CppSystem.IDisposable>());

            ItemUiContext.Instance._rightPanelItem = new Il2CppReferenceArray<CompoundItem>(new CompoundItem[] { _stash });
            _gridViews = stashPanel._simplePanel._containedGridsView?.GridViews;
        }

        private static void AddAllowedItems(Il2CppReferenceArray<Collider> colliders, bool ignoreLineOfSight)
        {
            foreach (Collider collider in colliders)
            {
                LootItem loot = collider.gameObject.GetComponentInParent<LootItem>();
                if (loot == null || loot.Item == null || _grid.Contains(loot.Item)) continue;
                if (!ignoreLineOfSight && !IsLineOfSight(loot.transform.position)) continue;

                LocationInGrid location = _grid.FindFreeSpace(loot.Item);
                if (location == null) continue;

                IItemOwner owner = loot.ItemOwner.Cast<IItemOwner>();
                Il2CppSystem.Action<RemoveItemEventArgs> handler = (Action<RemoveItemEventArgs>)(args => OnLootRemoved(owner, args));
                owner.add_RemoveItemEvent(handler);
                _watched.Add((owner, handler));

                _grid.PlaceItem(loot.Item, location);
            }
        }

        /**
         * Return true if the end position is within line of sight of the player
         */
        private static bool IsLineOfSight(Vector3 endPos)
        {
            // Start at the player's head. Linecast returns true if it hits a HighPolyCollider on the way
            Vector3 startPos = _world.MainPlayer.MainParts[BodyPartType.head].Position;
            return !Physics.Linecast(startPos, endPos, LayersMaskController.HighPolyWithTerrainMask);
        }

        /**
         * A nearby item left the world (the player took it, or someone else did): take it out of the panel too
         */
        private static void OnLootRemoved(IItemOwner owner, RemoveItemEventArgs args)
        {
            if (args.Status != CommandStatus.Succeed) return;

            Item item = args.Item;
            // Child items of items in the grid: the item itself is still there
            if (!Il2.Same(args.From.Container.ParentItem, item)) return;
            if (_grid == null || !_grid.Contains(item)) return;

            LocationInGrid location = _grid.GetItemLocation(item);
            ItemAddress address = _grid.CreateItemAddress(location);
            if (_gridViews != null)
            {
                foreach (GridView view in _gridViews)
                {
                    if (view == null) continue;
                    IRemoveHandler handler = view.Cast<IRemoveHandler>();
                    handler.OnItemRemoved(new RemoveItemEventArgs(item, address, CommandStatus.Begin, owner));
                    handler.OnItemRemoved(new RemoveItemEventArgs(item, address, CommandStatus.Succeed, owner));
                }
            }

            _grid.RemoveItem(item, location);
        }

        private static void Close()
        {
            _openPanel = null;
            _gridViews = null;
            foreach (var (owner, handler) in _watched) owner.remove_RemoveItemEvent(handler);
            _watched.Clear();

            if (_grid == null) return;
            Player player = _world != null ? _world.MainPlayer : null;
            foreach (Item item in _grid.ItemCollection.ItemsList.ToManagedList())
            {
                // Anything the player put into the panel is really in there: throw it on the ground
                if (player == null || item.CurrentAddress?.Container?.ID != GRIDNAME) continue;
                _grid.RemoveItem(item, _grid.GetItemLocation(item));
                item.CurrentAddress = player.InventoryController.CreateItemAddress();
                player.InventoryController.ThrowItem(item, true);
            }

            // The rest only pointed at loot in the world
            _grid.RemoveAll();
        }
    }
}
