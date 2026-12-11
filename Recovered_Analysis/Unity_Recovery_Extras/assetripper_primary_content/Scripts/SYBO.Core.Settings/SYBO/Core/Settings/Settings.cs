namespace SYBO.Core.Settings;

public static class Settings
{
	private static SettingsManager _manager;

	private static SettingsManager Manager => null;

	public static T Fetch<T>(bool fresh = false) where T : class
	{
		return null;
	}

	private static ISettingsReadWriter GetWriterForEnvironment()
	{
		return null;
	}

	private static ISettingsReader[] GetReadersForEnvironment()
	{
		return null;
	}
}
