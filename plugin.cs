using BepInEx;

namespace SolarEclipse
{
    [System.ComponentModel.Description(PluginInfo.Description)]
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class HarmonyPatches : BaseUnityPlugin
    {
        private void Awake()
        {
            Classes.QuickMonitorUI.EnsureStarted();
            Classes.DesktopOverlay.EnsureStarted();
            GorillaTagger.OnPlayerSpawned(OnPlayerSpawned);
        }

        public void OnPlayerSpawned() =>
            Patches.PatchHandler.PatchAll();
    }
}

