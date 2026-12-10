using BepInEx;
using BepInEx.Unity.IL2CPP;
using DrakiaXYZ.LootRadius.Helpers;
using DrakiaXYZ.LootRadius.Patches;

namespace DrakiaXYZ.LootRadius
{
    [BepInPlugin("xyz.drakia.lootradius", "DrakiaXYZ-LootRadius", "2.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class LootRadiusPlugin : BasePlugin
    {
        public override void Load()
        {
            Settings.Init(Config);
            PluginRunner.Start(this, update: NearbyLoot.Update);

            new GameStartedPatch().Enable();
            new LootPanelOpenPatch().Enable();
            new ReferenceCollectionAddPatch().Enable();
            new ReferenceCollectionRemovePatch().Enable();
            new GridCompatibilityPatch().Enable();
            new QuestItemDragPatch().Enable();
            new LootRadiusQuickMovePatch().Enable();
        }
    }
}
