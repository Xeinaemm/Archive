namespace Xeinaemm.Common;

internal static class Extensions
{
	private const int TICK_RATE_DELAY = 60;
	private static int NextTick;

	internal static void GetPriority(Pawn pawn)
	{
		var currentTick = Find.TickManager.TicksGame;
		if (currentTick < NextTick)
			return;
		pawn.CheckIfShouldUnloadInventory();
		pawn.CheckUrgentHaul();
		pawn.DesignateBlockers();
		pawn.CheckRoofs();
		NextTick = currentTick + TICK_RATE_DELAY;
	}

	internal static void LoadGame()
	{
		HaulCache.ResetCache();
		NextTick = 0;
	}
}
