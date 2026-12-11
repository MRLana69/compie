using SYBO.Subway.Analytics;

namespace SYBO.Subway.AssetManagement.Analytics
{
	public class AssetLoadCompletionDataEvent : AnalyticsDataEvent
	{
		private const string AssetId = "asset_id";

		private const string Latency = "latency";

		private const string Result = "result";

		public AssetLoadCompletionDataEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string id, bool success, long milliseconds)
		{
			return null;
		}
	}
}
