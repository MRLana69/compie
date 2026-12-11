using System;
using System.Collections.Generic;
using SYBO.Network.Connection;

namespace SYBO.Subway
{
	public static class FirebaseCrashlyticsWrapper
	{
		private const string CrashlyticsRegionKey = "region_code";

		private const string CrashlyticsNetworkType = "network_type";

		private const string CrashlyticsPlatformKey = "platform";

		private const string CrashlyticsLanguageKey = "language";

		private const string CrashlyticsUserIdKey = "subway_user_id";

		private const string CrashlyticsHasCloudSave = "has_cloud_save";

		private const string CrashlyticsProfileIdKey = "subway_profile_id";

		private const string CrashlyticsGameDataVersionKey = "game_data_version";

		private static List<CrashlyticsActionWrapper> _afterInit;

		public static void LogSubwayException(string message, Exception exception)
		{
		}

		public static void LogSubwayException(string message)
		{
		}

		public static void LogException(Exception exception)
		{
		}

		public static void Log(string message)
		{
		}

		private static void SetCustomKey(string key, string value)
		{
		}

		public static void AfterInit()
		{
		}

		private static int SortByDate(CrashlyticsActionWrapper x, CrashlyticsActionWrapper y)
		{
			return 0;
		}

		public static void SetRegion(string region)
		{
		}

		public static void SetPlatform(string region)
		{
		}

		public static void SetLanguage(string language)
		{
		}

		public static void SetProfileId(string profileId)
		{
		}

		public static void SetAuthID(string authId, bool isConnectedToProviders)
		{
		}

		public static void SetNetworkType(NetworkStatus type, bool status)
		{
		}

		public static void SetGameDataVersion(string version)
		{
		}
	}
}
