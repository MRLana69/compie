using SYBO.Ads.Data;

namespace SYBO.Subway.Analytics
{
	public class AdImpressionDataEvent : AnalyticsDataEvent
	{
		private const string Ab = "ab";

		private const string Country = "country";

		private const string Precision = "precision";

		private const string AdNetwork = "ad_network";

		private const string AdUnit = "ad_unit";

		private const string AuctionId = "auction_id";

		private const string InstanceId = "instance_id";

		private const string InstanceName = "instance_name";

		private const string SegmentName = "segment_name";

		private const string EncryptedCPM = "encrypted_cpm";

		private const string Revenue = "revenue";

		private const string ConversionValue = "conversion_value";

		private const string LifetimeRevenue = "lifetime_revenue";

		private const string DisplayTimeMs = "display_time_ms";

		public AdImpressionDataEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(ImpressionData data)
		{
			return null;
		}
	}
}
