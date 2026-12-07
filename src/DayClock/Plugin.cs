using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace DayClock;

[BepInPlugin(Guid, Name, Version)]
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "rkmax.DayClock";
    public const string Name = "DayClock";
    public const string Version = "0.1.0";

    internal static ManualLogSource Log;

    internal static ConfigEntry<bool> Show;
    internal static ConfigEntry<bool> ShowCountdown;
    internal static ConfigEntry<float> OffsetX;
    internal static ConfigEntry<float> OffsetY;

    private void Awake()
    {
        Log = Logger;
        Show = Config.Bind("Clock", "Show", true,
            "Show the day/night clock above the minimap.");
        ShowCountdown = Config.Bind("Clock", "ShowCountdown", true,
            "Show the real time left until night (by day) or until morning (at night).");
        OffsetX = Config.Bind("Clock", "OffsetX", 0f,
            new ConfigDescription("Moves the clock right (positive) or left (negative), in UI pixels.",
                new AcceptableValueRange<float>(-400f, 400f)));
        OffsetY = Config.Bind("Clock", "OffsetY", 0f,
            new ConfigDescription("Moves the clock up (positive) or down (negative), in UI pixels.",
                new AcceptableValueRange<float>(-400f, 400f)));

        new Harmony(Guid).PatchAll(typeof(Plugin).Assembly);
    }
}
