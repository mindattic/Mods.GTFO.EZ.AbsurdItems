# MindAttic project agent entrypoint

Read the shared protocol at ..\mindattic-agent-standard\AGENTS.md and this project's own
documentation. Common prompt commands are implemented by the shared runner; do not add a second
copy under a provider-specific command folder.

## Project context

This repo is GTFO.EZ.AbsurdItems, a GTFO.EZ companion mod (formerly GTFO.AbsurdItems; the local folder may still
be named that until it's renamed). The shared code (SharedOwner, the Insert/Delete toggles,
MessageHelper, ...) is compiled in from the GTFO.EZ.Shared git submodule at `external/GTFO.EZ.Shared`
(linked in `src/GTFO.EZ.AbsurdItems/GTFO.EZ.AbsurdItems.csproj`) - change it in the GTFO.EZ.Shared repo, then move the submodule.

## Golden rule: GTFO.EZ compatibility (GAI-T33, mirrors GTFO.EZ's G.EZ-T112)

GTFO.EZ is NOT merged into this mod - each stays its own repo, plugin and config - but GTFO.EZ's
`package/manifest.json` lists this mod as a Thunderstore dependency, so every GTFO.EZ install runs it
too. The two are therefore effectively always running together in the wild.

- **Harmony patches.** Before changing a Harmony patch here, check whether GTFO.EZ patches the same
  original method (real precedent: G.EZ-T108, a patch-ordering cycle between the two mods' loot
  patches on `GameDataInit.Initialize`). Order them with explicit `[HarmonyBefore]`/`[HarmonyAfter]`
  naming the other mod's GUID (`MindAttic.GTFO.EZ`, here `Plugin.GtfoEzGuid`; this mod is
  `MindAttic.GTFO.EZ.AbsurdItems`), never load order. Today the kit loot, the grenades and the Stim Pack
  run `[HarmonyAfter(Plugin.GtfoEzGuid)]` on `GameDataInit.Initialize`, and GTFO.EZ's empty-disabled-loot
  postfix runs after this mod under its own Harmony ID so the two "after"s cannot form a cycle again.
- **Names GTFO.EZ finds by reflection.** GTFO.EZ re-runs the kit loot by finding this mod's
  `GameDataInit.Initialize` postfix on a type named `ConsumablesAreKits` (no parameters), and hands over
  the host's level settings through the public type `GTFO.EZ.AbsurdItems.HostLevelSettings` (`Set`,
  `Clear`). Renaming either, or giving that postfix parameters, silently breaks host-following loot.
- **Settings.** Keep `.cfg` section/key names from colliding across the two mods' files, and when a
  setting starts or stops shaping the level, update GTFO.EZ's `AbsurdItemsLevel.IsLevelSetting` to match.
- **Versions.** When this mod's version bumps, flag it so GTFO.EZ's `manifest.json` dependency string
  (`MindAttic-GtfoEZAbsurdItems-X.Y.Z`) is updated to what is actually published - a stale pin breaks the
  auto-install for every new user. The family releases in lockstep through GTFO.EZ's `/publish`.
