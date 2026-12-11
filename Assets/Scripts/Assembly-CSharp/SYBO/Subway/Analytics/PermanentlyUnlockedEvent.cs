using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class PermanentlyUnlockedEvent : AnalyticsDataEvent
	{
		private const string ItemType = "item_type";

		private const string ItemId = "item_id";

		public PermanentlyUnlockedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(AnalyticsProductType type, string itemId, RewardOrigin origin)
		{
			return null;
		}
	}
}
