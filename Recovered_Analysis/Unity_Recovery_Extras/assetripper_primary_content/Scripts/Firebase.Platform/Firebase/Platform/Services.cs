namespace Firebase.Platform;

internal static class Services
{
	internal static IAppConfigExtensions AppConfig { set; }

	internal static IClockService Clock { set; }

	internal static ILoggingService Logging { set; }

	static Services()
	{
	}
}
