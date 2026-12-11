public static class InfiniteReviveManager
{
	private const int ONLINESETTINGS_KEYCAP_DEFAULT_VALUE = 1024;

	private const string ONLINESETTINGS_KEYCAP = "revive_key_cap";

	public static int keyCap => 0;

	public static bool CanBeOverriddenByOnlineSettings => false;

	private static string GetTestGroup(string defaultValue = "D")
	{
		return null;
	}

	public static int GetMaxNumberOfRevives(int defaultValue)
	{
		return 0;
	}

	public static bool NeedsKeyIncreaseWhenUsingVideos()
	{
		return false;
	}

	public static bool NeedsKeyIncreaseWhenUsingKeys()
	{
		return false;
	}
}
