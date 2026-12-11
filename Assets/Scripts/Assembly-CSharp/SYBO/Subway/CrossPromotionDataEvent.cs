using SYBO.Subway.Analytics;

namespace SYBO.Subway
{
	public class CrossPromotionDataEvent : AnalyticsDataEvent
	{
		private const string Impression = "xp_impression";

		private const string Click = "xp_click";

		private const string CampaignIdKey = "campaign_id";

		private const string CreativeIdKey = "creative_id";

		private const string TargetAppIdKey = "target_app_id";

		private const string ImpressionUuidKey = "impression_uuid";

		public CrossPromotionDataEvent(string name)
			: base(null)
		{
		}

		public static string GetImpressionUuid()
		{
			return null;
		}

		public static AnalyticsDataEvent AsClick(string campaign, string creative, string targetAppId, string impression)
		{
			return null;
		}

		public static AnalyticsDataEvent AsImpression(string campaign, string creative, string targetAppId, string impression)
		{
			return null;
		}
	}
}
