using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace BuildableItems;

[BepInPlugin(ModGUID, ModName, ModVersion)]
public class BuildableItemsPlugin : BaseUnityPlugin
{
    internal const string ModName = "BuildableItems";
    internal const string ModVersion = "1.0.7";
    internal const string Author = "RustyMods";
    public const string ModGUID = Author + "." + ModName;
    private readonly Harmony _harmony = new(ModGUID);
    public static BuildableItemsPlugin instance;
    public static Harmony harmony => instance._harmony;

    private static ConfigEntry<KeyCode> xRotation;
    private static ConfigEntry<KeyCode> zRotation;
    private static ConfigEntry<KeyCode> reset;
    private static ConfigEntry<Toggle> enableRotation;
    private static ConfigEntry<KeyCode> upOffset;
    private static ConfigEntry<KeyCode> downOffset;

    public static KeyCode xKey => xRotation.Value;
    public static KeyCode zKey => zRotation.Value;
    public static KeyCode resetKey => reset.Value;
    public static bool enableRot => enableRotation.Value is Toggle.On;
    public static KeyCode up => upOffset.Value;
    public static KeyCode down => downOffset.Value;

    public void Awake()
    {
        instance = this;

        enableRotation =
            ConfigManager.config("Placement", "_Enabled", Toggle.Off, "If on, extra placement keys are enabled");
        xRotation = ConfigManager.config("Placement", "X", KeyCode.Q,
            "Set key to rotate item piece in the x axis", false);
        zRotation = ConfigManager.config("Placement", "Z", KeyCode.E,
            "Set key to rotate item piece in the z axis", false);
        reset = ConfigManager.config("Placement", "Reset", KeyCode.Mouse2, "Set key to reset x & z rotation and height offset", false);
        upOffset = ConfigManager.config("Placement", "Up", KeyCode.UpArrow, "Set key to increase height offset",
            false);
        downOffset = ConfigManager.config("Placement", "Down", KeyCode.DownArrow,
            "Set key to decrease height offset", false);
        
        VersionHandshake.Init();
        
        var assembly = Assembly.GetExecutingAssembly();
        _harmony.PatchAll(assembly);
    }
    

    private void OnDestroy()
    {
        Config.Save();
    }

    public static void LogDebug(string msg)
    {
        instance.Logger.LogDebug(msg);
    }

    public static void LogWarning(string msg)
    {
        instance.Logger.LogWarning(msg);
    }

    public static void LogError(string msg)
    {
        instance.Logger.LogError(msg);
    }

    public static void LogInfo(string msg)
    {
        instance.Logger.LogInfo(msg);
    }
}