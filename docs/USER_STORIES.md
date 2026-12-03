---
codex: 1
project: Mods.GTFO.EZ.AbsurdItems
code: GAI
layer: stories
status: living
updated: 2026-10-18
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# Mods.GTFO.EZ.AbsurdItems — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| GAI-T1 | 2026-10-18 | docs | closed | Start the permanent ticket log in the workflow database | — |
| GAI-T2 | 2026-10-18 | fix | closed | Push initial project scaffolding so origin/main exists and pull stops failing | 3309db6 |
| GAI-T3 | 2026-10-18 | feature | closed | v1: GTFO.AbsurdItems mod - artifact buffs (from GTFO.EZ), Hand Grenade and Stim Pack (from GTFO.AbsurdWeapons), kits as loot in lockers and out in the open (Loot Mix + shared KitLoot), plus the shared Insert/Delete toggles | 73ec87c |
| GAI-T4 | 2026-10-18 | feature | closed | Shared code republished from GTFO.EZ: SharedOwner treats a switched-off GTFO.* mod as not installed, IsActive/TryGetSetting helpers | 2ff597c |
| GAI-T5 | 2026-10-18 | feature | closed | Master switch: [0. Mod] Enabled is the cfg's first entry; false and GTFO.AbsurdItems loads nothing | baf57f5 |
| GAI-T6 | 2026-10-18 | fix | closed | Hand Grenade keeps the glowstick's terminal names, so LIST/QUERY/PING show every Hand Grenade as a glow stick; give it its own (Hand Grenade, key HAND_GRENADE) | 645d804 |
| GAI-T7 | 2026-10-18 | fix | closed | Hand Grenade and Stim Pack numbers aren't held at 0 or more (a negative DrainPercentPerSecond grows the overheal without end, negative damage/heal); PickupCount/MaxCarried below 1 make empty pickups - validate them like the other settings | ba9fb30 |
| GAI-T8 | 2026-10-18 | fix | closed | Moved features lost players' settings: artifact buffs and Consumables Are Kits (GTFO.EZ) and Hand Grenade, Stim Pack, Loot Mix (GTFO.AbsurdWeapons) bind in a new cfg, so values tuned in the old mods' cfgs silently reset to defaults; import each key once from the old cfg when it isn't in AbsurdItems' yet | 88a5e61 |
| GAI-T9 | 2026-10-18 | fix | closed | Shared code from GTFO.EZ (G.EZ-T72/T75): warden message never cuts the game's own short; infinite-health check can't throw | — |
| GAI-T10 | 2026-10-18 | chore | closed | Renamed to GTFO.EZ.AbsurdItems (project, namespace, plugin GUID, network events, package name, docs) as a GTFO.EZ companion mod built on its core | 6ac3e98 |
| GAI-T11 | 2026-10-18 | fix | closed | Shared code from GTFO.EZ (G.EZ-T78/T79): WardenMessage became MessageHelper; Insert/Delete announce in the event log | — |
| GAI-T12 | 2026-10-19 | chore | closed | Align the GTFO.EZ family on one version, v13 (user request), documented in the READMEs and changelog; README review corrections | manifest + Plugin.VERSION 13.0.0 |
| GAI-T13 | 2026-10-19 | chore | wont-do | Convert tracked source files to LF line endings via .gitattributes, per HOUSE-LAW-13 (low priority) | — |
| GAI-T14 | 2026-10-19 | fix | closed | Picking up a Bold artifact during a Stim Pack overheal cut health back to max - an overheal above the old max is now left to drain (bughunt for v14; uncommitted) | ee006e5 |
| GAI-T15 | 2026-10-19 | fix | closed | Hand Grenade carry cap was applied to teammates' consumable storage on your game - only your own storage now (bughunt for v14; uncommitted) | 247c0d4 |
| GAI-T16 | 2026-10-19 | chore | closed | Bump GTFO.EZ.AbsurdItems to v14.0.0 with the GTFO.EZ family; changelog for GAI-T14/T15, and config/README wording that Hand Grenade damage counts the damage boosts (user request) | b927b53 |
| GAI-T17 | 2026-10-19 | docs | closed | Mark everything new as confirmed in play: drop the not-yet-confirmed notes from the READMEs and config text (user confirmed after in-game testing) | 4021ccc |
| GAI-T18 | 2026-10-20 | docs | closed | Publish GTFO.EZ.AbsurdItems docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/GTFO.EZ.AbsurdItems/ returns 200. Depends on MAT-T8. | .github/workflows/docs.yml |
| GAI-T19 | 2026-10-20 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | 3e2a59069190236bc4b4c2acfb60efa24da271c2 |
| GAI-T20 | 2026-10-21 | docs | closed | Update USER_STORIES.md | — |
| GAI-T21 | 2026-10-22 | docs | closed | Update USER_STORIES.md | — |
| GAI-T22 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| GAI-T23 | 2026-10-24 | feature | closed | Artifact glow (category-colored light + model tint: Aggressive red, Muted blue, Bold green) and Breadcrumbs (glow stick markers at opened containers/doors and newly entered areas) | ArtifactGlow.cs, Breadcrumbs.cs |
| GAI-T24 | 2026-10-24 | docs | closed | Reread and refresh README/package README: fix every Insert/Delete wording for the swap (Insert is now health, Delete is now ammo) | README.md |
| GAI-T25 | 2026-10-24 | chore | closed | Cut the v16 release: pull in GTFO.EZ.Shared's Insert/Delete swap and always-console-log fix (submodule bump), fix GTFO.* wording, rebuild and repackage dist/ | package/manifest.json |
| GAI-T26 | 2026-10-24 | chore | closed | Cut the v17 release: bump submodule to GTFO.EZ.Shared's Order cleanup, join CrashTestDummies/SkipDrop into the vN scheme, bump VERSION/manifest, rebuild and repackage dist/ | package/manifest.json |
| GAI-T27 | 2026-10-26 | chore | closed | Cut the v18 release: moves in step with the GTFO.* family's version number, bump VERSION/manifest, rebuild and repackage dist/ | package/CHANGELOG.md |
| GAI-T28 | 2026-11-01 | chore | closed | Rename repo to Mods.GTFO.EZ.AbsurdItems for mod organization (GitHub + folder + refs) | 682bb84cd5f98af41d4ac4b723f1559fddb80226 |
| GAI-T29 | 2026-11-01 | fix | closed | Verify/bug-hunt kits-as-loot balance, grenades out in the open, artifact glow/buffs; refresh docs, cut v19 release | No real bugs found in kits-as-loot/grenades-out-in-the-open/artifact glow+buffs after exhaustive review (incl. reflecting Modules-ASM.dll to confirm ePickupItemStatus only has PickedUp/PlacedInLevel); docs already accurate; v19 cut under GAI-T30 (2cb80f7) |
| GAI-T30 | 2026-11-01 | chore | closed | Cut the v19 release: bug-hunt pass found no new issues in kits/grenades/artifacts, bump VERSION/manifest, rebuild and repackage dist/ | 2cb80f7 on main; dotnet build 0 warnings/0 errors; dist/GTFO.EZ.AbsurdItems-19.0.0.zip built |
| GAI-T31 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| GAI-T32 | 2026-11-02 | fix | closed | Fix the open items the 2026-11-02 bughunt left for decision (host grenade removal waits for thrower fuse, reset fuse on reused glowsticks) | — |
| GAI-T33 | 2026-11-05 | docs | closed | Add golden-rule compatibility note to AGENTS.md (mirrors GTFO.EZ's G.EZ-T112 note) | AGENTS.md 'Golden rule: GTFO.EZ compatibility' (commit named GAI-T33) |
| GAI-T34 | 2026-11-05 | chore | closed | Bump BepInExPack_GTFO dependency to 3.2.4 and release v20.0.0 | already done: b8044fc + a5a0ee2 (v20.0.0, BepInExPack 3.2.4) |
| GAI-T35 | 2026-11-05 | docs | closed | Audit README(s) for accuracy against current code/config and v20 release | already done: fcf15ed (README v20 audit) |
| GAI-T36 | 2026-11-06 | feature | closed | A Hand Grenade pickup gives 2-5 grenades (random) instead of one, and the grenade carry cap is 20 | 46e29c8 |
| GAI-T37 | 2026-11-06 | feature | closed | Halo grenades: thrown instantly (no charge-up) with Halo's throw angle/speed/gravity/bounce converted to GTFO units; split into a Frag Grenade (detonates on hitting an enemy) and a Plasma Grenade (sticks to the enemy it hits, which panics and runs away or toward other enemies, never at the player) | b0e06f0 |
| GAI-T38 | 2026-11-06 | fix | closed | Team-visible artifact buffs (event-log line on every machine per pickup + team summary) and breadcrumbs for every agent, not just the local player | G.EZ-T122 f1ffe5e |
| GAI-T39 | 2026-11-06 | fix | closed | Always register the Hand Grenade (1203) and Stim Pack (1204) item datablocks whatever their Enabled setting, so host and clients always hold the same blocks; Enabled now only gates spawning (Loot Mix) - the injection no longer depends on it | 819e2df |
| GAI-T40 | 2026-11-06 | fix | closed | AbsurdItems' level-affecting settings ([Loot] kit loot and Loot Mix, Hand Grenade PickupCountMin/Max, Hand Grenade/Stim Pack Enabled) still come from each player's own .cfg, so a client can generate different consumable tables and grenade pickup counts than the host (GTFO.EZ only fingerprints and warns about them since G.EZ-T125): read them through a host-override hook the way GTFO.EZ's LevelSettings.Effective does, fed by GTFO.EZ's host values or AbsurdItems' own sync | becaa92 |
| GAI-T41 | 2026-11-06 | chore | closed | Bump to v21.0.0 and build the dist zip for the v21 release | — |
| GAI-T42 | 2026-11-06 | chore | closed | Publish v21.0.0 to Thunderstore | e957446 |
| GAI-T43 | 2026-11-06 | feature | closed | /publish: bumps all four GTFO.EZ mods in lockstep, builds each dist zip, publishes to Thunderstore in dependency order, commits and pushes | 45cd728 |
| GAI-T44 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| GAI-T45 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: open-ended bughunt loop, no concrete defect |
| GAI-T46 | 2026-11-27 | feature | closed | AbsurdItems is documented and ready for the v22 family release | children done |
| GAI-T47 | 2026-11-27 | feature | closed | AGENTS.md carries the GTFO.EZ compatibility golden rule, and docs/overview.md and package/README.md match v22 | children done |
| GAI-T48 | 2026-11-27 | docs | closed | docs/overview.md and package/README.md match v22: host-following loot settings (HostLevelSettings), Frag/Plasma grenades, artifact tally, and a link to the Thunderstore listing GtfoEZAbsurdItems | docs/overview.md, package/README.md, package/CHANGELOG.md (commit named GAI-T48) |
| GAI-T49 | 2026-11-27 | feature | wont-do | MS-59 check #2 (exists) fails: Thunderstore listing MindAttic/GtfoEZAbsurdItems shows the milestone release | portfolio reset: covered by the milestone's own tasks; the check passes when they are done (steward does not re-propose a declined check ticket) |
| GAI-T50 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | 86c37d5 |
| GAI-T51 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| GAI-T52 | 2026-11-30 | feature | closed | Built: artifact buffs, kit consumables, loot mix, Halo grenades and the Stim Pack | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T53 | 2026-11-30 | feature | closed | Built: artifacts that buff the team and are easy to find | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T54 | 2026-11-30 | feature | closed | As a player, I want collected artifacts to buff the team ([Artifacts]), so that picking them up pays off in the run | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T55 | 2026-11-30 | feature | closed | As a player, I want artifacts to glow, so that I can spot them | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T56 | 2026-11-30 | feature | closed | As a player, I want breadcrumbs ([Breadcrumbs]) that lead me through the level, so that I don't lose my way | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T57 | 2026-11-30 | feature | closed | Built: kit consumables, the loot mix, grenades and the Stim Pack | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T58 | 2026-11-30 | feature | closed | As a player, I want consumables to come as kits, so that one pickup refills a useful amount | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T59 | 2026-11-30 | feature | closed | As a player, I want to set what loot spawns and how much ([Loot]), so that a run has the supplies I like | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T60 | 2026-11-30 | feature | closed | As a player, I want a Stim Pack consumable ([Stim Pack]) that heals and boosts me | built: shipped in GtfoEZAbsurdItems v21 (8571d01); docs/overview.md |
| GAI-T61 | 2026-11-30 | feature | closed | Built: host and clients hold the same items and the host's loot settings | built: 819e2df (GAI-T39), becaa92 (GAI-T40) |
| GAI-T62 | 2026-11-30 | feature | closed | As a player, I want to install AbsurdItems from its Thunderstore listing, pulled in by GtfoEZ | built: v21.0.0 (8571d01), https://thunderstore.io/c/gtfo/p/MindAttic/GtfoEZAbsurdItems/ |
| GAI-T63 | 2026-11-30 | chore | closed | KitLoot.cs moves into AbsurdItems from GTFO.EZ.Shared, its only consumer: a local copy compiled from src, the Compile Include of the Shared file dropped (pulled forward by the Mods.GTFO.EZ.Shared comb, build-up repo 7) | 4098f36 |
| GAI-T64 | 2026-11-30 | chore | closed | Move external/GTFO.EZ.Shared from 39b34a4 to 3f4d61a (Shared HEAD: the GES-T17 send fix, F2.2 plumbing, KitLoot gone) and build, so every family mod compiles one documented Shared (part of GES-T20) | aec2e98 |
| GAI-T65 | 2026-12-01 | feature | closed | Built: configured from its own .cfg - the master switch, settings carried over once from GTFO.EZ and AbsurdWeapons, values held to sane ranges, changed defaults moved once | built: baf57f5 (GAI-T5), ba9fb30 (GAI-T7), GAI-T8, 46e29c8 (GAI-T36) |
| GAI-T66 | 2026-12-01 | feature | closed | Built: a changed default reaches existing installs once - a setting still on its old default moves to the new one, a value a player set is never overwritten ([Internal] migration version) | built: 46e29c8 (GAI-T36, the grenade carry cap 6 -> 20) |
| GAI-T67 | 2026-12-01 | feature | closed | Membrane of E1: Plugin binds every feature's settings behind the master switch, runs the config import and default migrations after every bind, injects the item MonoBehaviours, applies every Harmony patch and starts the grenade upkeep and artifact glow drivers | built: 73ec87c (Plugin.cs) |
| GAI-T68 | 2026-12-01 | chore | closed | Abstract and rebuild the changed-defaults migration on GTFO.EZ.Shared's ConfigDefaults (R14): Plugin.ApplyDefaultMigrations is a near-copy of the family scheme (GES-T30); the table moves to ConfigMigrations.cs and calls ConfigDefaults.Migrate, the old [Internal] 'AbsurdItems Default Migration Version' marker carried over once so a migration never re-runs | ConfigMigrations.cs, Plugin.cs, csproj links Shared ConfigDefaults.cs (commit named GAI-T68) |
| GAI-T69 | 2026-12-01 | chore | closed | Abstract and rebuild HostLevelSettings on GTFO.EZ.Shared's HostValues (R14): the public reflection hook stays, the per-entry read-through (Effective) becomes Shared's in-memory swap of the keys the host sends (GTFO.EZ sends only AbsurdItemsLevel.IsLevelSetting keys), readers use entry.Value, the .cfg never written | HostLevelSettings.cs, ConsumablesAreKits.cs, Grenades.cs, Plugin.cs, csproj links Shared HostValues.cs (commit named GAI-T69) |
| GAI-T70 | 2026-12-01 | chore | closed | Abstract and rebuild Sounds.Play on GTFO.EZ.Shared's GameSounds.Play (R14, GES-T32): the grenade sound settings and the per-key rate limit stay in Sounds.cs, the play-by-name with its one warning per failing event comes from Shared | Sounds.cs, csproj links Shared GameSounds.cs (commit named GAI-T70) |
| GAI-T71 | 2026-12-01 | chore | open | Abstract and rebuild the grenade blast plumbing (Explosion, AreaDamage, LockDamage in Blast.cs) on one family copy in GTFO.EZ.Shared (R14): it was ported from GTFO.EZ.AbsurdWeapons and has drifted (AbsurdWeapons' AreaDamage keeps the burst out of a ceiling just above, this copy lifts 0.2 m blind); BurstFlash stays per mod (Il2Cpp injects by full name); GrenadeModel moves to the grenade code | — |
| GAI-T72 | 2026-12-01 | chore | open | Abstract and rebuild the small helpers copied across the GTFO.EZ family on GTFO.EZ.Shared (R14): DataBlocks.Clone (also AbsurdWeapons), LocalPlayerDamage.IsMine (also GTFO.EZ), NonNegative/AtLeastOne setting ranges (NonNegative also in GTFO.EZ), and the ' (!)' modded-item name mark (also AbsurdWeapons) | — |
| GAI-T73 | 2026-12-01 | chore | closed | Remove Formulas.AreaFalloff and its tests: no product code calls it since the blasts use HaloGrenades.Falloff (GAI-T37); the stale 'Hand Grenade' wording in Formulas follows the Frag/Plasma names | Formulas.cs, FormulasTests.cs (commit named GAI-T73) |
| GAI-T74 | 2026-12-01 | feature | closed | Membrane of F2.1: the compatibility rule (GAI-T33) and the v22 docs (GAI-T48) meet where they name the same things - the rule's GUIDs, patch-ordering attributes and .cfg sections must match what the code declares and GTFO.EZ's own rule, and the docs' settings and file map must match every Config.Bind and the Shared pin (GAI-T64); proven by one recorded cross-read of all three against the code | cross-read run 36/36 at b5598b7 (note); commit named GAI-T74 |
| GAI-T75 | 2026-12-01 | chore | open | ArtifactBuffs' NameOf and the inline NickName in Announce use Shared's PlayerNames.Of with fallback 'Someone' (debt, R14) | — |
| GAI-T76 | 2026-12-03 | chore | closed | Commit the regenerated docs/USER_STORIES.md before the workspace reset (MAT-T541) | 3c7dc76 |
| GAI-T77 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| GAI-T78 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
