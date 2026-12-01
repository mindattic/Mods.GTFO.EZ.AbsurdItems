using System;
using BepInEx.Configuration;
using MindAttic.GTFO.Shared;

namespace GTFO.EZ.AbsurdItems;

/// <summary>
/// This mod's changed defaults. BepInEx keeps whatever value is already in an existing .cfg, so a setting
/// still on its old default is moved to its new one once, by the family's one scheme
/// (<see cref="ConfigDefaults"/> in GTFO.EZ.Shared, GAI-T68); a value a player set is never overwritten.
/// Changing a default: add a line with the next version number and the old default.
/// </summary>
internal static class ConfigMigrations
{
    private static readonly (int Version, string Section, string Key, object OldDefault)[] DefaultMigrations =
    {
        // GAI-T36: carry up to 20 (the Hand Grenade's, carried over to both grenades by ConfigImport, GAI-T37)
        (1, "Frag Grenade", "MaxCarried", 6),
        (1, "Plasma Grenade", "MaxCarried", 6),
    };

    // Before GAI-T68 this mod counted its migrations under its own key; the family's scheme reads
    // [Internal] Config Migration Version. An install that already ran them carries its count over once,
    // so none runs again over a value the player set back, and the old key leaves the .cfg.
    private const string OldMarkerKey = "AbsurdItems Default Migration Version";
    private const string MarkerDescription =
        "Internal bookkeeping - do not edit. Tracks which one-time default migrations have already run.";

    // After every setting is bound (and after ConfigImport, so an imported old default moves on too).
    internal static void Apply(ConfigFile config)
    {
        try
        {
            CarryOldMarker(config);
            ConfigDefaults.Migrate(config, DefaultMigrations, Plugin.NAME);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogWarning($"Config: couldn't apply the default migrations. {e.Message}");
        }
    }

    private static void CarryOldMarker(ConfigFile config)
    {
        var old = config.Bind("Internal", OldMarkerKey, 0, MarkerDescription);
        var reached = old.Value;
        config.Remove(old.Definition);
        if (reached <= 0) return;
        var marker = config.Bind("Internal", "Config Migration Version", 0, MarkerDescription);
        if (marker.Value < reached) marker.Value = reached;
    }
}
