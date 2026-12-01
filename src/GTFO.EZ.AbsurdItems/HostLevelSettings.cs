using System.Collections.Generic;
using BepInEx.Configuration;
using MindAttic.GTFO.Shared;

namespace GTFO.EZ.AbsurdItems;

/// <summary>
/// GAI-T40: the host's values for this mod's level-affecting settings ([Loot] - the kit loot and
/// Loot Mix - which grenades and Stim Packs may spawn, and how many grenades a pickup holds), while
/// you're in someone else's lobby. Every machine builds the level from its own data, so these must be
/// the host's. The swap itself is the family's one (<see cref="HostValues"/> in GTFO.EZ.Shared, GAI-T69):
/// the host's values replace your own in memory, never in your .cfg, and leaving the lobby puts your own
/// back, so everything that shapes the level just reads its setting's Value.
///
/// GTFO.EZ fills this (by reflection, on this public type) from the host values its level-settings
/// sync already receives (G.EZ-T125/T128) - only the settings that shape a level - before it re-applies
/// the level tweaks and runs the kit loot again. Without GTFO.EZ nothing ever sets it, and your own
/// values are used.
/// </summary>
public static class HostLevelSettings
{
    private static HostValues? _values;

    /// <summary>Whether host values are held (in someone else's lobby, after the host sent them).</summary>
    public static bool Active => _values?.Active ?? false;

    // After every setting is bound (only when the mod is switched on).
    internal static void Init(ConfigFile config) => _values = new HostValues(config, Plugin.NAME);

    /// <summary>
    /// The host's values, keyed "Section/Key" as in this mod's .cfg (a bool as 1/0). A setting the
    /// host didn't send keeps your own value. Null or empty clears.
    /// </summary>
    public static void Set(IDictionary<string, float>? values)
    {
        if (_values != null && _values.Set(values)) Grenades.RefreshPickupRanges();
    }

    /// <summary>Back to your own values (left the lobby, or hosting yourself).</summary>
    public static void Clear()
    {
        if (_values != null && _values.Clear()) Grenades.RefreshPickupRanges();
    }
}
