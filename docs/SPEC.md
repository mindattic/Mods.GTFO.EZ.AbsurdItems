---
layer: spec
status: living
---
# Mods.GTFO.EZ.AbsurdItems — Product specification

> The complete product, written down before it is built (owner, 2026-11-30, MAT-T360). Every epic, feature and
> story the finished product will have is listed here, built or not. The ticket tree mirrors this file one to one:
> every ID below is a ticket. Nothing gets built unless it is here, and anything taken out of here is closed wont-do
> in the tree. `docs/RELEASE.md` says which part of this the current milestone delivers.

## 1. Product definition
In `docs/ECOSYSTEM.md` (the workspace's source), this repo is a product in the Mods family, a GTFO.EZ family member built on Mods.GTFO.EZ.Shared and released with the family by Mods.GTFO.EZ.

GTFO.EZ.AbsurdItems is the GTFO.EZ family's item and loot mod: artifact buffs, glow and breadcrumbs, consumables as
kits, a configurable loot mix, Halo-style Frag and Plasma grenades and a Stim Pack. GtfoEZ depends on it on
Thunderstore. The finished product is the v22 release: loot settings follow the host, the compatibility rule with
GTFO.EZ is written down, and the docs match v22. No new items are added.

## 2. Scope boundary
### 2.1 In the product
- Artifact buffs, artifact glow and breadcrumbs.
- Consumables are kits, the loot mix, Frag/Plasma grenades and the Stim Pack.
- Host-following loot settings and identical item registration on every machine.
### 2.2 Never in the product
- New items, consumables or loot systems.
- Syncing personal values (Stim Pack numbers, artifact percentages) beyond the local-only audit's findings.
- Open-ended bug hunts or soaks.

## 3. Users and roles
- **Player / host:** installs it (usually pulled in by GtfoEZ) and tunes `[Artifacts]`, `[Loot]`, grenade and Stim Pack sections.
- **GTFO.EZ:** hands a client the host's loot values through `HostLevelSettings` before the kit loot re-runs.

## 4. Requirements

### E1. Absurd items and loot — GAI-T52 — built
#### F1.1 Artifacts — GAI-T53 — built
- **S1.1.1 Artifact buffs** — GAI-T54 — built
  Acceptance: Given artifacts collected, when the tally rises, then the configured team buffs apply.
- **S1.1.2 Artifact glow** — GAI-T55 — built
- **S1.1.3 Breadcrumbs** — GAI-T56 — built

#### F1.2 Loot and consumables — GAI-T57 — built
- **S1.2.1 Consumables are kits** — GAI-T58 — built
- **S1.2.2 Loot mix** — GAI-T59 — built
  Acceptance: Given `[Loot]` weights, when a level builds, then spawned loot follows them.
- **S1.2.3 Frag and Plasma Grenades** — GAI-T37 — built. Evidence: b0e06f0.
  Acceptance: Given a Plasma Grenade thrown at a wall or enemy, when it hits, then it sticks and blows 0.9 s later.
- **S1.2.4 Stim Pack** — GAI-T60 — built
- **S1.2.5 Grenade sounds from Shared (debt)** — GAI-T70 — built
  Acceptance: Given a grenade throw, bounce or stick, then its sound plays through Mods.GTFO.EZ.Shared's `GameSounds`
  (GES-T32); the mod keeps its `[Sounds]` settings and the per-key rate limit.
- **S1.2.6 Blast plumbing from Shared (debt)** — GAI-T71 — open
  Acceptance: Given a grenade going off, then its damage, stagger, lock damage and effect come from one family copy in
  Mods.GTFO.EZ.Shared (with AbsurdWeapons' ceiling fix); the mod keeps its `BurstFlash` and the grenade model.
  Needs a pulled-forward Shared story first.
- **T1.2.7 Remove the dead AreaFalloff (debt)** — GAI-T73 — open

#### F1.3 Items in multiplayer — GAI-T61 — built
- **S1.3.1 Items registered on every machine** — GAI-T39 — built. Evidence: 819e2df.
- **S1.3.2 Loot settings follow the host** — GAI-T40 — built. Evidence: becaa92.
  Acceptance: Given a client in the host's lobby, when the level builds, then the host's `[Loot]` values are used and the client's `.cfg` is not written.
- **S1.3.3 GtfoEZAbsurdItems on Thunderstore** — GAI-T62 — built. Evidence: v21.0.0 (8571d01); `build.ps1` builds the zip.
- **S1.3.4 Host values from Shared (debt)** — GAI-T69 — built
  Acceptance: Given S1.3.2, then it runs on Mods.GTFO.EZ.Shared's `HostValues` (GES-T31); the mod keeps the public
  `HostLevelSettings` facade GTFO.EZ finds by reflection.

#### F1.4 Configured from its .cfg — GAI-T65 — built
- **S1.4.1 Master switch** — GAI-T5 — built. Evidence: baf57f5.
  Acceptance: Given `[0. Mod] Enabled = false`, when the game starts, then the mod loads nothing.
- **S1.4.2 Settings held to sane ranges** — GAI-T7 — built. Evidence: ba9fb30.
- **S1.4.3 Old settings carried over once** — GAI-T8 — built
  Acceptance: Given a key moved here from GTFO.EZ or AbsurdWeapons and not yet in this mod's .cfg, when the mod loads, then the old file's value is copied once.
- **S1.4.4 Changed defaults reach old configs** — GAI-T66 — built. Evidence: 46e29c8.
  Acceptance: Given a setting still on its old default, when the mod loads, then it moves to the new default once; a value the player set is never touched.
- **S1.4.5 Defaults from Shared (debt)** — GAI-T68 — built
  Acceptance: Given S1.4.4, then it runs on Mods.GTFO.EZ.Shared's `ConfigDefaults` (GES-T30), the old marker carried
  over so nothing re-runs; the mod keeps only its migration table.

#### E1 membrane and family helpers
- **Membrane: Absurd items works as one** — GAI-T67 — built. Evidence: 73ec87c (`Plugin.cs`).
  Plugin binds every feature's settings behind the master switch, runs the import and migrations after the binds,
  injects the item MonoBehaviours, patches, and starts the grenade upkeep and artifact glow.
- **Small family helpers from Shared (debt)** — GAI-T72 — open
  Acceptance: Given datablock cloning, the own-player check, setting ranges and the modded-item name mark, then each
  is Mods.GTFO.EZ.Shared's one helper. Needs a pulled-forward Shared story first.

### E2. AbsurdItems v22 release — GAI-T46 — built (MS-59)
#### F2.1 Compatibility rule and docs match v22 — GAI-T47 — built (MS-59)
- **S2.1.1 GTFO.EZ compatibility golden rule in AGENTS.md** — GAI-T33 — built
  Acceptance: Given AGENTS.md, when read, then it carries the same compatibility rule as GTFO.EZ's (G.EZ-T112).
- **S2.1.2 Docs match v22** — GAI-T48 — built
  Acceptance: Given `docs/overview.md` and `package/README.md`, when read, then they cover HostLevelSettings, the grenades, the artifact tally and link the listing.
- **Membrane: Docs and compatibility rule works as one** — GAI-T74 — built
  Acceptance: Given the rule and both docs, when every GUID, ordering attribute, .cfg section/key and Shared file they
  name is checked against the source and GTFO.EZ's rule, then all match; the check is recorded in the close note (R9).
The v22 package itself ships with the family release (G.EZ-T143 in Mods.GTFO.EZ).

## 5. Non-functional requirements
- BepInExPack_GTFO and GTFO-API on the current GTFO build. Old settings migrate once from GTFO.EZ/AbsurdWeapons.

## 6. Interfaces and dependencies
- **Platform (per `docs/ECOSYSTEM.md`):** common code: Mods.GTFO.EZ.Shared; shipping: the family release in Mods.GTFO.EZ (G.EZ-T143, which requires GAI-T33 and GAI-T48); the plan: MindAttic.Tickets.
- **Compiles in:** Mods.GTFO.EZ.Shared. **Depended on by:** GtfoEZ (Thunderstore). **Receives settings from:** GTFO.EZ.
- **Released by:** the lockstep family `/publish` in Mods.GTFO.EZ.

## 7. Release sequence
1. **MS-59 — AbsurdItems v22 release** (active): E2. This is the finished product.

## 8. Change log
| Date | Change to scope | Ticket |
|---|---|---|
| 2026-11-30 | Specification written from overview, BIBLE, RELEASE, code and ticket history | MAT-T399 |
| 2026-11-30 | MAT-T462 single-source pass: 1 renamed (GAI-T33), 0 buckets dissolved, 0 requires added here (G.EZ-T143 now requires GAI-T33 and GAI-T48), 0 platform re-points | MAT-T474 |
| 2026-12-01 | Build-up comb (MAT-T484): F2.1 membrane GAI-T74 (requires GAI-T33, T48; GAI-T48 now requires the buildable debt GAI-T68, T69, T70, T73, since the docs' file map follows it); built F1.4 "Configured from its .cfg" (GAI-T65; pre-tree GAI-T5, T7, T8 seated; GAI-T66 filed) and E1's membrane GAI-T67 (`Plugin.cs`), which no story covered; debt S1.2.5 (GAI-T70), S1.3.4 (GAI-T69) and S1.4.5 (GAI-T68) move copied family plumbing onto Mods.GTFO.EZ.Shared; debt S1.2.6 (GAI-T71) and the family helpers (GAI-T72) wait for Shared stories; GAI-T73 removes dead code | GAI-T65 |
