using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MegastoreSimulatorMod
{
    [BepInPlugin(MyGUID, PluginName, VersionString)]
    public class Plugin : BaseUnityPlugin
    {
        private const string MyGUID = "com.lordkyzr.megastoresimulator.mod";
        private const string PluginName = "MegastoreSimulatorMod";
        private const string VersionString = "1.0.0";

        private static readonly Harmony Harmony = new Harmony(MyGUID);

        public static ManualLogSource Log;

        public static ConfigEntry<int> MinProductCount;
        public static ConfigEntry<float> MinBasketBudget;

        // Static flag for toggling the hack in-game
        public static bool BoostEnabled = false;

        private void Awake()
        {
            Log = Logger;

            // Bind configuration settings with defaults (7 items, $1250 budget)
            MinProductCount = Config.Bind("General", "MinProductCount", 7, "Minimum number of items each customer will purchase when boost is enabled.");
            MinBasketBudget = Config.Bind("General", "MinBasketBudget", 1250f, "Minimum shopping budget for each customer when boost is enabled.");

            Log.LogInfo($"Plugin {PluginName} is loaded!");

            // Apply Harmony patches
            Harmony.PatchAll();
        }

        private void Update()
        {
            // Listen for F4 key press to toggle boost
            if (Input.GetKeyDown(KeyCode.F4))
            {
                BoostEnabled = !BoostEnabled;
                Log.LogInfo($"Customer boost toggled. Enabled={BoostEnabled}");

                // Show an in-game timed tooltip notification using the game's TooltipUI
                if (TooltipUI.Instance != null)
                {
                    string status = BoostEnabled ? "ENABLED" : "DISABLED";
                    TooltipUI.Instance.ShowTimedTooltipWithFullText($"Customer Boost: {status}", null);
                }
            }
        }
    }

    [HarmonyPatch(typeof(StockManager), "GetProductCount")]
    public static class GetProductCountPatch
    {
        [HarmonyPostfix]
        public static void Postfix(ref int __result)
        {
            if (Plugin.BoostEnabled && Plugin.MinProductCount != null)
            {
                __result = Mathf.Max(__result, Plugin.MinProductCount.Value);
            }
        }
    }

    [HarmonyPatch(typeof(StockManager), "GetBasketBudget")]
    public static class GetBasketBudgetPatch
    {
        [HarmonyPostfix]
        public static void Postfix(ref float __result)
        {
            if (Plugin.BoostEnabled && Plugin.MinBasketBudget != null)
            {
                __result = Mathf.Max(__result, Plugin.MinBasketBudget.Value);
            }
        }
    }
}
