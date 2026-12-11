using System;
using Info.Localization;
using Kiloo.Common.Backend;

namespace Info
{
	public static class OnlineSettingsManager
	{
		private const string DEBUG_LOGS_TAG = "[OnlineSettingsManager]: ";

		private const string BASE_URL = "https://onlinesettings.kiloo-games.com/";

		private const string FILENAME = "settings";

		private static OnlineSettings<OnlineSettingsData> _onlineSettings;

		private static LocalizedOnlineSettings _localizedOnlineSettings;

		private static bool _initialized;

		private static string _filePath;

		public static Action onNewSettingsDownloaded;

		private static readonly Globals.BuildPurpose[] TEST_TIME_BUILDS_SUPPORTED;

		public static OnlineSettingsData data => null;

		public static LocalizedOnlineSettings localizedData => null;

		public static void Initialize()
		{
		}

		public static void DownloadNow()
		{
		}

		private static void CheckInitialization()
		{
		}

		private static void OnNewSettingsDownloaded()
		{
		}

		private static void InitializeLocalizedSettings()
		{
		}

		private static void LogWarning(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
