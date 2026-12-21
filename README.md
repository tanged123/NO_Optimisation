### NO Optimisation
Bunch of optimisations for both client and (especially headless) server.

Most of the client optimisations are distance based, with the goal that if something is far from you, that it can be updated less often (or not at all) without a noticeable effect.
On both the client and server optimisations, some functions are disabled that are entirely redundant to run and just caused lower performance for no reason.

Every part can be toggled in configs. When ran on client, headless server configs aren't visible, and vice versa on headless server where client only configs aren't populated to prevent clutter.
Client configs can be changed live, server/headless server config changes need a server restart.

One day I'm hopefully not tired and stop putting off writing a more comprehensive readme + config descriptions.

---

### Nuclear Option 0.35 update (this fork)

The upstream code targets game version 0.34.2 (Unity 2022.3). Nuclear Option 0.35 moved to Unity 6 and changed
several of the methods this mod replaces. This branch compiles against 0.35 and brings those patches in line:

- **Build**: references come from the game folder (`-p:GameDir=...`): game and Unity 6 assemblies from
  `NuclearOption_Data\Managed`, BepInEx and HarmonyX from `BepInEx\core`. Only nuget.org packages are needed.
  `MyPluginInfo` is now a plain source file. `-p:Deploy=false` builds without copying into `BepInEx\plugins`.
- **Detector optimisation**: 0.35's `TargetDetector.VisualCheck` already skips scenery and adds a visibility range
  check, so the replacement of that method was removed (it would have undone the range check). The radar and LoS
  request filters stay.
- **Livery load stutter**: 0.35 split `LiveryBehaviour.Load` into `GetLiveryData` (load) and `Load` (apply). The RGB24
  preflight now intercepts `GetLiveryData`, keeping vanilla's one-shot fallback rule.
- **HUD markers**: the `CombatHUD.UpdateMarkers` replacement respects 0.35's `drawUnitMarkers` (off while the 3D
  cockpit HUD draws markers) and runs after other mods' prefixes.
- **Objective HUD markers**: while the 3D cockpit HUD is on, vanilla's `ObjectiveOverlayManager.Update` runs as is
  (it hides the flat overlays), so they no longer reappear over the 3D HUD.
- **Missiles (server)**: cruise missile terrain following uses `PhysicsLayers.AutopilotAvoid` like vanilla (now
  includes water), and `ServerFixedUpdate` keeps 0.35's underwater check.
- **Headless server**: the laser replacement uses 0.35's damage model (power and charge ratio, range/air density
  effectiveness, damage tick rate, beam wander, near clip); flare and fire particle water checks use `WaterManager`;
  the removed `Afterburner.EnableAudio` and `EscapeCapsule.unitName` are gone from the patches.

Known gaps: on a headless server, skipped effects (shockwaves, flares, visual bullets) are not written to 0.35's ACMI
telemetry recording. On clients, culled visual bullets are likewise missing from local ACMI recordings.
