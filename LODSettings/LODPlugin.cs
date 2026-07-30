using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace LODSettings;

[BepInPlugin(MyGUID, PluginName, VersionString)]
public class LODSettingsPlugin : BasePlugin
{
    private const string MyGUID = "com.cabeca1143.LODSettings";
    private const string PluginName = "LODSettings";
    private const string VersionString = "1.0.0";

    internal static ManualLogSource Logger;
    internal static ConfigEntry<float> LodBiasConfig;

    public override void Load()
    {
        Logger = Log;
        
        LodBiasConfig = Config.Bind(
            "General", 
            "LOD Bias", 
            7.5f, 
            new ConfigDescription("Adjust the Level of Detail (LOD) bias to fix asset pop-in. Higher values render high-quality objects further away.", new AcceptableValueRange<float>(1f, 15f))
        );

        LodBiasConfig.SettingChanged += (sender, args) =>
        {
            float roundedValue = MathF.Round(LodBiasConfig.Value, 2);
            
            if (LodBiasConfig.Value != roundedValue)
            {
                LodBiasConfig.Value = roundedValue;
            }
            else
            {
                QualitySettings.lodBias = roundedValue;
                Logger.LogInfo($"LOD Bias updated live to {roundedValue}");
            }
        };

        Logger.LogInfo($"Patching Camera...");
        Harmony.CreateAndPatchAll(typeof(LODSettingsPlugin));
        Logger.LogInfo($"Done!");
    }

    [HarmonyPatch(typeof(CameraManager), nameof(CameraManager.Awake))]
    [HarmonyPostfix]
    static void RenderDistance_BruteForce_Patch()
    {
        QualitySettings.lodBias = LodBiasConfig.Value;
    }
}