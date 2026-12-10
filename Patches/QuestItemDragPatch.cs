using System.Reflection;
using DrakiaXYZ.LootRadius.Helpers;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;

namespace DrakiaXYZ.LootRadius.Patches
{
    internal class QuestItemDragPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GridView).GetMethod(nameof(GridView.CanDrag));
        }

        [PatchPrefix]
        public static bool PatchPrefix(GridView __instance, ref bool __result, ItemContext itemContext)
        {
            // Only quest items in our panel are held back, everything else runs the original
            if (!itemContext.Item.QuestItem || __instance._itemOwner?.ID != NearbyLoot.GRIDID) return true;

            __result = false;
            return false;
        }
    }
}
