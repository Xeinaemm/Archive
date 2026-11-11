namespace Xeinaemm.Common;

internal static class DeconstructionExtensions
{
	internal static void DesignateBlockers(this Pawn pawn) => Task.Run(() =>
	{
		if (!Settings.EnableSmartDeconstruction)
			return;

		static IEnumerable<Thing> GetConstructable(Pawn pawn)
		{
			foreach (var item in pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.BuildingFrame))
				yield return item;
			foreach (var item in pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.Blueprint))
				yield return item;
		}

		foreach (var x in GetConstructable(pawn))
		{
			var thing = GenConstruct.FirstBlockingThing(x, pawn);
			if (thing == null || pawn.Map.designationManager.HasMapDesignationOn(thing))
				continue;

			if (thing.def.category == ThingCategory.Plant)
				pawn.Map.designationManager.AddDesignation(new Designation(thing, DesignationDefOf.CutPlant));
			else if (thing.def.category == ThingCategory.Item && thing.def.EverHaulable)
				pawn.Map.designationManager.AddDesignation(new Designation(thing, DesignationDefOf.Haul));
			else if (thing.def.category == ThingCategory.Building && thing.def.mineable)
				pawn.Map.designationManager.AddDesignation(new Designation(thing, DesignationDefOf.Mine));
			else if (thing.def.category == ThingCategory.Building)
				pawn.Map.designationManager.AddDesignation(new Designation(thing, DesignationDefOf.Deconstruct));
		}
	});

	internal static void CheckRoofs(this Pawn pawn) => Task.Run(() =>
	{
		if (!Settings.EnableSmartDeconstruction)
			return;

		static IEnumerable<Designation> GetRemovable(Pawn pawn)
		{
			foreach (var item in pawn.Map.designationManager.designationsByDef[DesignationDefOf.Mine])
				yield return item;
			foreach (var item in pawn.Map.designationManager.designationsByDef[DesignationDefOf.MineVein])
				yield return item;
			foreach (var item in pawn.Map.designationManager.designationsByDef[DesignationDefOf.Deconstruct])
				yield return item;
		}

		foreach (var designation in GetRemovable(pawn).Where(x => x.target.Cell.IsValidRoof(pawn.Map) && !pawn.Map.areaManager.NoRoof[x.target.Cell]))
		{
			var edifice = designation.target.Cell.GetEdifice(pawn.Map);
			if (edifice != null && edifice.def.holdsRoof)
			{
				for (var i = 0; i < GenRadial.NumCellsInRadius(6.9f); i++)
				{
					var cell = designation.target.Cell + GenRadial.RadialPattern[i];
					if (cell.IsValidRoof(pawn.Map) && !WithinRangeOfRoofHolder(cell, pawn))
					{
						if (!pawn.Map.areaManager.NoRoof[cell])
							pawn.Map.areaManager.NoRoof[cell] = true;

						if (pawn.Map.areaManager.BuildRoof[cell])
							pawn.Map.areaManager.BuildRoof[cell] = false;
					}
				}
			}
		}

		foreach (var cell in pawn.Map.areaManager.NoRoof.ActiveCells)
			if (!cell.Roofed(pawn.Map) && pawn.Map.areaManager.NoRoof[cell])
				pawn.Map.areaManager.NoRoof[cell] = false;
		pawn.Map.areaManager.AreaManagerUpdate();
	});

	internal static AcceptanceReport CanDesignateCell(AcceptanceReport acceptanceReport, IntVec3 c, Designator __instance)
	{
		if (!Settings.EnableSmartDeconstruction)
			return acceptanceReport;

		if (c.IsValidRoof(__instance.Map))
			return !__instance.Map.areaManager.NoRoof[c];
		return acceptanceReport;
	}

	private static bool WithinRangeOfRoofHolder(IntVec3 cell, Pawn pawn)
	{
		var connected = false;
		pawn.Map.floodFiller.FloodFill(cell, x => x.IsValidRoof(pawn.Map) && x.InHorDistOf(cell, 6.9f), x =>
		{
			var edifice = x.GetEdifice(pawn.Map);
			if (edifice != null && edifice.def.holdsRoof && !pawn.Map.designationManager.AllDesignationsAt(x).Any(x =>
					x.def == DesignationDefOf.Deconstruct ||
					x.def == DesignationDefOf.Mine ||
					x.def == DesignationDefOf.MineVein))
			{
				connected = true;
				return true;
			}
			return false;
		});
		return connected;
	}

	private static bool IsValidRoof(this IntVec3 cell, Map map) =>
		cell.InBounds(map) &&
		cell.Roofed(map) &&
		(cell.GetRoof(map).VanishOnCollapse || Settings.RemoveThickRoof);
}