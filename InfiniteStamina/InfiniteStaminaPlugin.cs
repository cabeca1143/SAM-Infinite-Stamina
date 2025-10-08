using BepInEx;
using HarmonyLib;

namespace InfiniteStamina;

[BepInPlugin(MyGUID, PluginName, VersionString)]
public class InfiniteStaminaPlugin : BaseUnityPlugin
{
    private const string MyGUID = "com.cabeca143.InfiniteStamina";
    private const string PluginName = "InfiniteStamina";
    private const string VersionString = "1.0.0";

    private static readonly Harmony Harmony = new(MyGUID);

    private void Awake()
    {
        Logger.LogInfo($"Loading {PluginName}...");
        Harmony.PatchAll(typeof(InfiniteStaminaPlugin));
        Logger.LogInfo($"{PluginName} loaded!");
    }

    [HarmonyPatch(typeof(PlayerManager), "FixedUpdate")]
    [HarmonyPostfix]
    static void Stamina_Patch(PlayerManager __instance)
    {
        __instance.stamina = __instance.maxStamina;
    }
}