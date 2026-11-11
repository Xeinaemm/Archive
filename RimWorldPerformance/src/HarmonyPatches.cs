namespace Xeinaemm;

[StaticConstructorOnStartup]
internal static class HarmonyPatches
{
	static HarmonyPatches()
	{
		var harmony = new Harmony("xeinaemm.rimworld.performance");

		if (Settings.EnableDebugLogging)
			Harmony.DEBUG = true;

		harmony.Patch(original: AccessTools.Method(typeof(Game), nameof(Game.LoadGame)),
			postfix: new HarmonyMethod(typeof(Extensions), nameof(Extensions.LoadGame)));
		harmony.Patch(AccessTools.Method(typeof(JobGiver_Work), "GetPriority"),
			postfix: new HarmonyMethod(typeof(Extensions), nameof(Extensions.GetPriority)));

		harmony.Patch(AccessTools.Method(typeof(Designator_AreaNoRoof), "CanDesignateCell"),
			postfix: new HarmonyMethod(typeof(DeconstructionExtensions), nameof(DeconstructionExtensions.CanDesignateCell)));

		harmony.Patch(AccessTools.Method(typeof(PawnUtility), nameof(PawnUtility.GetMaxAllowedToPickUp), [typeof(Pawn), typeof(ThingDef)]),
			prefix: new HarmonyMethod(typeof(HaulingExtensions), nameof(HaulingExtensions.GetMaxAllowedToPickUp)));
		harmony.Patch(AccessTools.Method(typeof(PawnUtility), nameof(PawnUtility.CanPickUp)),
			prefix: new HarmonyMethod(typeof(HaulingExtensions), nameof(HaulingExtensions.CanPickUp)));
	}
}