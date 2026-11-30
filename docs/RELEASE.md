---
layer: release
status: living
---
# GTFO.EZ.AbsurdItems — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A GTFO.EZ companion mod for item and pickup changes: artifact buffs, Halo grenades, a Stim Pack and kit loot.

## 2. The milestone: AbsurdItems v22 release {#milestone}
- **Milestone:** MS-59, "Mods.GTFO.EZ.AbsurdItems v22 release"
- **Published means:** GtfoEZAbsurdItems v22 on Thunderstore
  (https://thunderstore.io/c/gtfo/p/MindAttic/GtfoEZAbsurdItems/), shipped by the family `/publish` and pinned
  by GtfoEZ.
- **The natural stopping point:** loot settings follow the host (GAI-T40), the compatibility rule with GTFO.EZ
  is written down, and the README matches v22.

## 3. Done when (acceptance checks)
1. build — `src/GTFO.EZ.AbsurdItems/GTFO.EZ.AbsurdItems.csproj` builds clean with `build.ps1` on main.
2. exists — the Thunderstore listing shows v22.
3. signoff — the owner plays a co-op drop: kits, grenades and stims match the host.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | GAI-T46 v22 release readiness | Docs and compatibility rule ready for v22 | GAI-T47 Docs and compatibility rule (990): GAI-T33, GAI-T48 |

The release itself is G.EZ-T143 in Mods.GTFO.EZ (the family `/publish`). The whole product, built and unbuilt,
is in [`SPEC.md`](SPEC.md); this milestone is its last.

## 5. Out of scope (not before this milestone)
None: this milestone finishes the product. Ideas rejected for good are in `docs/SPEC.md` §2.2 "Never in the
product".

## 6. Current verified state
- GtfoEZAbsurdItems 21.0.0 is live on Thunderstore (API, 2026-11-27).
- Host-following loot settings (becaa92 GAI-T40), Halo 3 grenades (b0e06f0 GAI-T37), team artifact tally
  (f1ffe5e GAI-T38).

## 7. Decision record
- 2026-11-27 — charter drafted from README/git log/tickets; Legion vote: Approve, plurality quorum reached,
  5 of 9 voters answered, consensus 1.0, no dissent.
- Triage (G.EZ-T147): 4 open → done 2 (T34, T35), duplicate 0, wont-do 1 (T45), kept 1 (T33), new tasks 1 (T48).
- 2026-11-30 — MAT-T360 consolidation: 4 open → done 0, superseded 0, wont-do 0, kept 4 (README targets reworded
  to `docs/overview.md` and `package/README.md`); spec: built 10, active 2, next milestones 0 stories (MS-59 is
  the finished product).
