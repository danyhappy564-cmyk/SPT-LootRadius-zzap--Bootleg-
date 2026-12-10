using System.Reflection;
using Comfort.Common;
using DrakiaXYZ.LootRadius.Helpers;
using EFT;
using EFT.InventoryLogic;
using Il2CppSystem.Collections.Generic;

namespace DrakiaXYZ.LootRadius.Patches
{
    class LootRadiusQuickMovePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(ItemManipulator).GetMethod(nameof(ItemManipulator.QuickFindAppropriatePlace));
        }

        [PatchPrefix]
        public static void PatchPrefix(ref IEnumerable<CompoundItem> targets)
        {
            // If we're not in-raid, do nothing
            if (targets == null || !Singleton<GameWorld>.Instantiated) return;

            // Don't do anything if the only target isn't the loot radius grid
            var list = targets.ToManagedList();
            if (list.Count != 1 || list[0]?.Grids is not { Length: > 0 } grids || !NearbyLoot.IsOurs(grids[0])) return;

            // Replace the targets with the default inventory only
            var equipment = new List<CompoundItem>();
            equipment.Add(Singleton<GameWorld>.Instance.MainPlayer.Inventory.Equipment);
            targets = equipment.Cast<IEnumerable<CompoundItem>>();
        }
    }
}
