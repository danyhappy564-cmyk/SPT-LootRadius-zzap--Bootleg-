using System.Reflection;
using DrakiaXYZ.LootRadius.Helpers;
using EFT.InventoryLogic;

namespace DrakiaXYZ.LootRadius.Patches
{
    /**
     * The game's reference grid never touches item addresses. That is what we want for loot lying in the world, but an item the player
     * moves into the panel has just lost its old address and would end up without one.
     */
    internal class ReferenceCollectionAddPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ReferenceGrid.GridItemReferenceCollection).GetMethod(nameof(ReferenceGrid.GridItemReferenceCollection.Add));
        }

        [PatchPostfix]
        public static void PatchPostfix(Item item, Grid grid, LocationInGrid location)
        {
            if (NearbyLoot.IsOurs(grid) && item.CurrentAddress == null)
            {
                item.CurrentAddress = grid.CreateItemAddress(location);
            }
        }
    }

    internal class ReferenceCollectionRemovePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ReferenceGrid.GridItemReferenceCollection).GetMethod(nameof(ReferenceGrid.GridItemReferenceCollection.Remove));
        }

        [PatchPostfix]
        public static void PatchPostfix(Item item, Grid grid)
        {
            if (NearbyLoot.IsOurs(grid) && item.CurrentAddress?.Container?.ID == NearbyLoot.GRIDNAME)
            {
                item.CurrentAddress = null;
            }
        }
    }

    /**
     * Don't allow moving items around inside the panel, but allow adding new items
     */
    internal class GridCompatibilityPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(Grid).GetMethod(nameof(Grid.CheckCompatibility));
        }

        [PatchPostfix]
        public static void PatchPostfix(Grid __instance, Item item, ref bool __result)
        {
            if (NearbyLoot.IsOurs(__instance))
            {
                __result = !__instance.Contains(item);
            }
        }
    }
}
