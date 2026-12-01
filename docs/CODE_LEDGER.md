# Code ledger: Mods.GTFO.EZ.AbsurdItems

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger Mods.GTFO.EZ.AbsurdItems`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 23 of 23 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `build.ps1` | GAI-T62 | assigned | developer build into the mod-manager profile and the Thunderstore zip the listing ships (S1.3.3) |
| `src/GTFO.EZ.AbsurdItems/ArtifactBuffs.cs` | GAI-T54 | assigned | artifact buffs and the team tally (S1.1.1); history credited the grenade story GAI-T37 (R12) |
| `src/GTFO.EZ.AbsurdItems/ArtifactGlow.cs` | GAI-T55 | assigned | artifact glow (S1.1.2) |
| `src/GTFO.EZ.AbsurdItems/Blast.cs` | GAI-T71 | assigned | debt: blast plumbing copied from AbsurdWeapons and drifted, to one copy in Shared (R14); GrenadeModel moves to the grenade code |
| `src/GTFO.EZ.AbsurdItems/Breadcrumbs.cs` | GAI-T56 | assigned | breadcrumbs (S1.1.3) |
| `src/GTFO.EZ.AbsurdItems/ConfigImport.cs` | GAI-T8 | assigned | old settings carried over once from GTFO.EZ and AbsurdWeapons (F1.4); history credited GAI-T37 (R12) |
| `src/GTFO.EZ.AbsurdItems/ConfigMigrations.cs` | GAI-T66 | assigned | this mod's changed-defaults table (S1.4.4) and the one-time carry of its old marker; the scheme is Shared's ConfigDefaults since GAI-T68 |
| `src/GTFO.EZ.AbsurdItems/ConsumablesAreKits.cs` | GAI-T57 | assigned | consumables as kits and the loot mix (S1.2.1, S1.2.2: one feature, R1); history credited the host-settings fix GAI-T40 (R12) |
| `src/GTFO.EZ.AbsurdItems/DataBlocks.cs` | GAI-T72 | assigned | debt: datablock clone copied in AbsurdWeapons, to Shared (R14) |
| `src/GTFO.EZ.AbsurdItems/GrenadePanic.cs` | GAI-T37 | assigned | an enemy a Plasma Grenade sticks to panics (S1.2.3) |
| `src/GTFO.EZ.AbsurdItems/Grenades.cs` | GAI-T37 | assigned | the Frag and Plasma Grenade items, throw, pickups, carry cap and upkeep (S1.2.3); history credited the KitLoot move chore GAI-T63 (R12, R22) |
| `src/GTFO.EZ.AbsurdItems/HaloGrenade.cs` | GAI-T37 | assigned | a player-thrown grenade's flight, stick and blast (S1.2.3) |
| `src/GTFO.EZ.AbsurdItems/HostLevelSettings.cs` | GAI-T69 | assigned | the public host-values hook (S1.3.2), rebuilt on Shared's HostValues (R14) |
| `src/GTFO.EZ.AbsurdItems/KitLoot.cs` | GAI-T57 | assigned | the kit lottery behind Consumables Are Kits and Loot Mix's extras (S1.2.1, S1.2.2: one feature, R1) |
| `src/GTFO.EZ.AbsurdItems/LocalPlayerDamage.cs` | GAI-T72 | assigned | debt: own-player check copied in GTFO.EZ, to Shared (R14) |
| `src/GTFO.EZ.AbsurdItems/NonNegative.cs` | GAI-T72 | assigned | debt: setting ranges (GAI-T7's behaviour) copied in GTFO.EZ, to Shared (R14) |
| `src/GTFO.EZ.AbsurdItems/Plugin.cs` | GAI-T67 | assigned | E1's membrane: master switch (GAI-T5), binds every feature, import and migrations after the binds, starts the drivers (R13, R17) |
| `src/GTFO.EZ.AbsurdItems/Pure/Formulas.cs` | GAI-T57 | assigned | item numbers for the grenades and the Stim Pack's name (F1.2, R1); dead AreaFalloff removed by GAI-T73 |
| `src/GTFO.EZ.AbsurdItems/Pure/HaloGrenades.cs` | GAI-T37 | assigned | Halo 3's grenade numbers (S1.2.3) |
| `src/GTFO.EZ.AbsurdItems/Sounds.cs` | GAI-T70 | assigned | the grenade sound settings, played through Shared's GameSounds (R14) |
| `src/GTFO.EZ.AbsurdItems/StimPack.cs` | GAI-T60 | assigned | the Stim Pack and its overheal (S1.2.4); history credited GAI-T37 (R12) |
| `tests/GTFO.EZ.AbsurdItems.Tests/FormulasTests.cs` | GAI-T57 | assigned | tests of Formulas (F1.2) |
| `tests/GTFO.EZ.AbsurdItems.Tests/HaloGrenadesTests.cs` | GAI-T37 | assigned | tests of HaloGrenades (S1.2.3) |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `build.ps1` | accounted | GAI-T62 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/ArtifactBuffs.cs` | accounted | GAI-T54 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/ArtifactGlow.cs` | accounted | GAI-T55 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Blast.cs` | accounted | GAI-T71 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Breadcrumbs.cs` | accounted | GAI-T56 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/ConfigImport.cs` | accounted | GAI-T8 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/ConfigMigrations.cs` | accounted | GAI-T66 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/ConsumablesAreKits.cs` | accounted | GAI-T57 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/DataBlocks.cs` | accounted | GAI-T72 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/GrenadePanic.cs` | accounted | GAI-T37 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Grenades.cs` | accounted | GAI-T37 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/HaloGrenade.cs` | accounted | GAI-T37 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/HostLevelSettings.cs` | accounted | GAI-T69 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/KitLoot.cs` | accounted | GAI-T57 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/LocalPlayerDamage.cs` | accounted | GAI-T72 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/NonNegative.cs` | accounted | GAI-T72 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Plugin.cs` | accounted | GAI-T67 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Pure/Formulas.cs` | accounted | GAI-T57 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Pure/HaloGrenades.cs` | accounted | GAI-T37 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/Sounds.cs` | accounted | GAI-T70 | assigned |  |
| `src/GTFO.EZ.AbsurdItems/StimPack.cs` | accounted | GAI-T60 | assigned |  |
| `tests/GTFO.EZ.AbsurdItems.Tests/FormulasTests.cs` | accounted | GAI-T57 | assigned |  |
| `tests/GTFO.EZ.AbsurdItems.Tests/HaloGrenadesTests.cs` | accounted | GAI-T37 | assigned |  |
