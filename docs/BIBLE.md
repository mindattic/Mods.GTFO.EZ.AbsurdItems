---
layer: bible
status: living
---
# GTFO.EZ.AbsurdItems — Project Bible

> Single source of truth for what GTFO.EZ.AbsurdItems IS, is NOT, and the rules that keep it
> coherent. README says how to build and run it; this says how to think about it. The finish line
> lives in `docs/RELEASE.md`.

## 1. The one sentence {#GAI-§1}
A GTFO.EZ companion mod that changes items and pickups: artifact buffs, Halo 3 Frag and Plasma
Grenades, an overheal Stim Pack, and loot made of a few small kits.

## 2. The product promise {#GAI-§2}
- Artifacts buff whoever picks them up for the rest of the level, announced to the team.
- New consumables are thrown or used instantly and synced to every player.
- Every feature has its own switch; `[0. Mod] Enabled` turns the whole mod off.
- In someone else's lobby the loot settings are the host's (HostLevelSettings).

## 3. What it is NOT {#GAI-§3}
- Not a difficulty mod (GTFO.EZ) or a weapons mod (GTFO.EZ.AbsurdWeapons).
- Not merged into GTFO.EZ: it stays its own repo, plugin and config, but GTFO.EZ installs it as a
  Thunderstore dependency.

## 4. Architecture canon {#GAI-§4}
```
 Plugin.cs ── DataBlocks (items 1203 Frag, 1204 Stim, 1205 Plasma, always registered)
   ├─ ArtifactBuffs / ArtifactGlow / Breadcrumbs
   ├─ Grenades / HaloGrenade / GrenadePanic / Blast   (Pure/HaloGrenades.cs constants)
   ├─ StimPack / LocalPlayerDamage
   ├─ ConsumablesAreKits (+ Shared KitLoot)
   └─ HostLevelSettings (host's [Loot] values, handed over by GTFO.EZ)
 external/GTFO.EZ.Shared (SharedOwner, InfiniteToggles, MessageHelper, RemoteEvents, KitLoot)
```
### 4.1 Projects
`src/GTFO.EZ.AbsurdItems` (plugin, `Pure/` formulas), `tests/GTFO.EZ.AbsurdItems.Tests`, `package/`.
### 4.2 Domain nouns
Artifact (Bold, Aggressive, Muted), kit, Loot Mix, Frag Grenade, Plasma Grenade, Stim Pack.
### 4.3 Key verbs
Register items, re-run kit loot with the host's values, broadcast throw/stick/detonate events,
announce artifact pickups and the team tally.

## 5. The Laws {#GAI-§5}
Inherits `MindAttic.HouseRules.md` by reference.
1. {#GAI-LAW-1} Items are registered whatever their `Enabled`; `Enabled` only controls spawning.
2. {#GAI-LAW-2} GTFO.EZ compatibility: explicit Harmony ordering by GUID on shared patch targets,
   no colliding config keys, and a version bump is flagged so GTFO.EZ's dependency pin follows.
3. {#GAI-LAW-3} Shared code changes in GTFO.EZ.Shared, then the submodule moves.
4. {#GAI-LAW-4} Releases go out in lockstep with the GTFO.EZ family.

## 6. Verified state {#GAI-§6}
GtfoEZAbsurdItems 21.0.0 is live on Thunderstore (API, 2026-11-27) and pinned by GtfoEZ 21.0.0.

## 7. Active frontier {#GAI-§7}
See `docs/RELEASE.md`: the v22 family release.

## 8. Quality bar {#GAI-§8}
Builds clean with `build.ps1`; the feature has a switch; it matches across host and clients;
`package/README.md` and the CHANGELOG describe it.

## 9. Glossary {#GAI-§9}
- **Kit** — a small health, tool or ammo pack with 1–2 charges, replacing mixed consumables.
- **Loot Mix** — adds grenades and stims to the kit loot.
