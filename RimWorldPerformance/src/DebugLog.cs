namespace Xeinaemm;

internal static class DebugLog
{
	internal static void Message(string x, [CallerMemberName] string member = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
	{
		if (Settings.EnableDebugLogging)
			Log.Message($"[{DateTime.Now:HH:mm:ss}] [Xeinaemm] [{Path.GetFileNameWithoutExtension(file)}] [{member}:{line}] {x}");
	}
}