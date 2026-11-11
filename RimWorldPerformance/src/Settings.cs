namespace Xeinaemm;

public class Settings : ModSettings
{
	private static bool _enableDebugLogging;
	private static bool _enableSmartHauling = true;
	private static bool _enableSmartDeconstruction = true;
	private static bool _removeThickRoof;

	public static bool EnableDebugLogging => _enableDebugLogging;
	public static bool EnableSmartHauling => _enableSmartHauling;
	public static bool EnableSmartDeconstruction => _enableSmartDeconstruction;
	public static bool RemoveThickRoof => _removeThickRoof;

	public static void DoSettingsWindowContents(Rect inRect)
	{
		var ls = new Listing_Standard();
		ls.Begin(inRect);

		ls.CheckboxLabeled("Enable debug mode", ref _enableDebugLogging, "Enables game to output detailed information about game.");
		ls.Gap();

		ls.CheckboxLabeled("Enable smart hauling", ref _enableSmartHauling, "Enables pawns to use new hauling algorithm.");
		ls.Gap();

		ls.CheckboxLabeled("Enable smart deconstruction", ref _enableSmartDeconstruction, "Enable pawns handle deconstruction and mining in a safe and efficient way.");
		if (_enableSmartDeconstruction)
			ls.CheckboxLabeled("Remove thick roof", ref _removeThickRoof, "Enable game to treat the thick roof as removable.");
		ls.Gap();

		ls.Gap();
		if (Widgets.ButtonText(new Rect(0f, ls.CurHeight, 180f, 29f), "Reset settings"))
		{
			_enableDebugLogging = false;
			_enableSmartHauling = true;
			_enableSmartDeconstruction = true;
			_removeThickRoof = false;
		}
		ls.End();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.Look(ref _enableDebugLogging, "enableDebugLogging", false);
		Scribe_Values.Look(ref _enableSmartHauling, "enableSmartHauling", true);
		Scribe_Values.Look(ref _enableSmartDeconstruction, "enableSmartDeconstruction", true);
		Scribe_Values.Look(ref _removeThickRoof, "removeThickRoof", false);
	}
}