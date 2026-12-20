using System.Runtime.CompilerServices;
using HarmonyLib;
using NO_OPT.Modules;
using NuclearOption.Jobs;

namespace NO_OPT.Generic;

[OptimisationModule(ModuleScope.Any, "--- Generic ---", "0. Enable Detector Optimisations",
    true, "Disables redundant LoS/Radar/Datalink detection checks for scenery props, this can " +
          "massively boost client FPS and server UPS on scenery prop-heavy maps.")]
internal sealed class DetectorOptimisations : OptimisationModule
{
    // TO-DO: Check how much of this all is even needed on a remote client/non host?
    // seems to intentionally be running on client without IsServer for GameManager.IsLocalAircraft(attachedUnit)
    // but what part(s) are even necessary there?

    // 0.35 note: TargetDetector.VisualCheck now skips Scenery itself (and adds a visibility range check), and it
    // queues LoS requests directly instead of calling RequestLoSCheck. The old VisualCheck replacement was dropped,
    // since it would undo the visibility check. The two request filters below still cover radar and any other
    // callers.

    [HarmonyPatch]
    internal static class DetectorPatches
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool ShouldIgnoreTarget(Unit target) => target is Scenery;

        [HarmonyPatch(typeof(DetectorManager), nameof(DetectorManager.RequestLoSCheck))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static bool RequestLoSCheckPrefix(Unit target) => !ShouldIgnoreTarget(target);

        [HarmonyPatch(typeof(DetectorManager), nameof(DetectorManager.RequestRadarCheck))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static bool RequestRadarCheckPrefix(Unit target) => !ShouldIgnoreTarget(target);
    }
}
