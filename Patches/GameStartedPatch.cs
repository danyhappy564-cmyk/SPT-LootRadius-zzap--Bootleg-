using System.Reflection;
using DrakiaXYZ.LootRadius.Helpers;
using EFT;

namespace DrakiaXYZ.LootRadius.Patches
{
    public class GameStartedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return typeof(GameWorld).GetMethod(nameof(GameWorld.OnGameStarted));
        }

        [PatchPostfix]
        public static void PatchPostfix(GameWorld __instance)
        {
            NearbyLoot.OnRaidStarted(__instance);
        }
    }
}
