public class RemoteNotificationControl
{
	public delegate void RemoteNotificationsEnabledHandler(string token, string oldToken);

	private const string CACHED_DEVICE_TOKEN_KEY = "remote_notifications_cached_device_token";

	private static bool _cachedDeviceTokenLoaded;

	private static string _cachedDeviceToken;

	public static void Disable()
	{
	}

	public static void Enable(RemoteNotificationsEnabledHandler completionHandler, string soundToPlay)
	{
	}

	private static string CacheTokenAndGetOldIfChanged(string token)
	{
		return null;
	}

	public static string GetDeviceToken()
	{
		return null;
	}

	private static string ByteArrayToHex(byte[] barray)
	{
		return null;
	}
}
