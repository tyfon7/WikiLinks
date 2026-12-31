using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace WikiLinks
{
    [BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            Settings.Init(Config);

            ContextMenuPatches.Enable();
            QuestPatches.Enable();
        }
    }
}
