using System.Collections.Generic;
using AppRefresh;
using Kiloo.Common.Backend;
using UnityEngine;

namespace Kiloo.Analytics
{
	public static class Manager
	{
		private const string ONLINESETTINGS_ANALYTICS_ENABLED_KEY = "kiloo_analytics_enabled";

		private const string ONLINESETTINGS_ANALYTICS_SERVER_URL_KEY = "kiloo_analytics_url";

		private const string ONLINESETTINGS_ANALYTICS_SAMPLE_SIZE_KEY = "kiloo_analytics_sample";

		private const string ONLINESETTINGS_ANALYTICS_MAXIMUM_SEND_TIME_KEY = "kiloo_analytics_maximum_send_time";

		private const string ONLINESETTINGS_ANALYTICS_REQUEST_TIME_WINDOW_KEY = "kiloo_analytics_request_time_window";

		private const string ONLINESETTINGS_ANALYTICS_SAVE_ENABLED_KEY = "kiloo_analytics_save_enabled";

		private const string ONLINESETTINGS_ANALYTICS_SEND_ENABLED_KEY = "kiloo_analytics_send_enabled";

		private const bool DEFAULT_ANALYTICS_ENABLED = false;

		private const string DEFAULT_ANALYTICS_SERVER_URL = "http://logger.kiloo-games.com/";

		private const float DEFAULT_ANALYTICS_SAMPLE_SIZE = 0f;

		private const float DEFAULT_ANALYTICS_MAXIMUM_SEND_TIME = 3f;

		private const float DEFAULT_ANALYTICS_REQUEST_TIME_WINDOW = 2f;

		private const bool DEFAULT_ANALYTICS_SAVE_ENABLED = true;

		private const bool DEFAULT_ANALYTICS_SEND_ENABLED = true;

		private const int SESSION_PAUSE_SECONDS = 120;

		private static readonly EventRemoteLogger _eventRemoteLogger;

		private static bool _isPartOfSample;

		private static bool _initialized;

		public static bool isPartOfSample => false;

		public static float userSampleValue => 0f;

		public static bool isSupportedOnPlatform => false;

		static Manager()
		{
		}

		private static void OnHasRefreshed(RefreshType refreshType)
		{
		}

		public static void LogEvent(EventType eventType, bool overrideSample = false, string extra = null)
		{
		}

		private static void LogEventData(Event eventData)
		{
		}

		private static void UpdateSettings(bool overrideSample = false)
		{
		}

		public static void Initialize(bool overrideSample = false)
		{
		}

		public static void LogEvent(string eventName, Dictionary<string, object> parameters = null)
		{
		}

		private static bool Sample()
		{
			return false;
		}

		private static void OnFinishedDownloadingOnlineSettings()
		{
		}

		private static void InitializeOrUpdate()
		{
		}

		private static void Log(string msg, Object context = null)
		{
		}

		private static void LogWarn(string msg, Object context = null)
		{
		}

		private static void LogErr(string msg, Object context = null)
		{
		}
	}
}
