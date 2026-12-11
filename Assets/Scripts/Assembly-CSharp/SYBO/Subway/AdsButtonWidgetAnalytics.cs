using SYBO.Subway.Analytics;

namespace SYBO.Subway
{
	public static class AdsButtonWidgetAnalytics
	{
		public static void LogClickedAs(AdsButtonAnalyticsType type, string adPlacementID, bool adReady, string screenName)
		{
		}

		public static void LogServedAs(AdsButtonAnalyticsType type, string adPlacementID, bool hasCompleted, string screenName)
		{
		}

		private static void ConfigureCustom(AdsButtonAnalyticsType type, string adPlacementID, RewardedAdEvent adEvent)
		{
		}
	}
}
