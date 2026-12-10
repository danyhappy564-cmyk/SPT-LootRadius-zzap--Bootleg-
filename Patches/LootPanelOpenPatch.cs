using System.Reflection;
using DrakiaXYZ.LootRadius.Helpers;
using EFT.InventoryLogic;
using EFT.UI;
using Task = Il2CppSystem.Threading.Tasks.Task;

namespace DrakiaXYZ.LootRadius.Patches
{
    public class LootPanelOpenPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return HarmonyLib.AccessTools.FirstMethod(typeof(ItemsPanel), m => m.Name == nameof(ItemsPanel.Show) && m.GetParameters().Length > 1);
        }

        [PatchPostfix]
        public static void PatchPostfix(
            ItemsPanel __instance,
            Task __result,
            ItemContext sourceContext,
            CompoundItem lootItem,
            InventoryController inventoryController,
            ItemsPanel.EItemsTab currentTab,
            SortingTable sortingTable)
        {
            // A loot item means there's a right hand panel already
            if (lootItem != null) return;
            NearbyLoot.OnPanelShow(__instance, __result, sourceContext, inventoryController, currentTab, sortingTable);
        }
    }
}
