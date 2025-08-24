using BepInEx;
using HarmonyLib;
using Gley.TrafficSystem;
using Microsoft.Win32.SafeHandles;

namespace SilentStreets
{ 
    internal static class PluginInfo
    {
        internal const string GUID = "mato.silentstreets";
        internal const string NAME = "SilentStreets";
        internal const string VERSION = "1.0.0";
    }

    [BepInPlugin(PluginInfo.GUID, PluginInfo.NAME, PluginInfo.VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        void Awake()
        {
            new Harmony(PluginInfo.GUID).PatchAll();

            Logger.LogInfo($"Plugin {{{PluginInfo.NAME}}} v{PluginInfo.VERSION} is loaded.");
        }
    }

    [HarmonyPatch(typeof(VehicleComponent))]
    static class VehicleComponentPatch
    {
        [HarmonyPostfix, HarmonyPatch("Initialize")]
        static void Initialize_Postfix(VehicleComponent __instance) => __instance.gameObject.SetActive(false);

        [HarmonyPostfix, HarmonyPatch("OnEnable")]
        static void OnEnable_Postfix(VehicleComponent __instance) => __instance.gameObject.SetActive(false);

        [HarmonyPostfix, HarmonyPatch("ActivateVehicle")]
        static void ActivateVehicle_Postfix(VehicleComponent __instance) => __instance.gameObject.SetActive(false);
    }
}
