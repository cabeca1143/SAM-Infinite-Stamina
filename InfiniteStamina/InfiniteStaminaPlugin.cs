using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace InfiniteStamina;

[BepInPlugin(MyGUID, PluginName, VersionString)]
public class InfiniteStaminaPlugin : BasePlugin
{
    private const string MyGUID = "com.cabeca1143.InfiniteStamina";
    private const string PluginName = "InfiniteStamina";
    private const string VersionString = "1.0.0";

    internal static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;
        Logger.LogInfo($"Patching Stamina...");
        Harmony.CreateAndPatchAll(typeof(InfiniteStaminaPlugin));
        Logger.LogInfo($"Done!");
    }

    [HarmonyPatch(typeof(PlayerManager), "FixedUpdate")]
    [HarmonyPostfix]
    static void Stamina_Patch(PlayerManager __instance)
    {
        __instance.stamina = __instance.maxStamina;
    }
}