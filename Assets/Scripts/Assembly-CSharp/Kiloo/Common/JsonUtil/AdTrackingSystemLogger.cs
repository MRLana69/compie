using Kiloo.Common.Ads;

namespace Kiloo.Common.JsonUtil
{
	public class AdTrackingSystemLogger
	{
		private static AdSystemEventLogger _adSystemEventLogger;

		public static void SetAdSystemEventLogger(AdSystemEventLogger adSystemEventLogger)
		{
		}

		public static void LogFlow(AdType adType, AdLocationInfo adLocation, string flowId, string result)
		{
		}

		public static void LogFlow(AdType adType, string adLocationId, string providerTier, string flowId, string result)
		{
		}

		public static void LogAttemptToShowButtonFlow(AdLocationInfo adLocation)
		{
		}

		public static void LogAttemptToShowButtonFlow(AdLocationInfo adLocation, bool isCached)
		{
		}

		public static void LogAttemptToShowButtonFlow(AdLocationInfo adLocation, string result)
		{
		}

		public static void LogVideoAdButtonClick(AdLocationInfo adLocation)
		{
		}

		public static void LogAttemptToCacheResult(AdType adType, string providerTier, string result)
		{
		}

		private static string GetAdPrefix(AdType adType)
		{
			return null;
		}
	}
}
