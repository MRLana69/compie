using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class BoxOpenedEvent : AnalyticsDataEvent
	{
		private const string BoxType = "box_type";

		public BoxOpenedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string id, RewardOrigin origin)
		{
			return null;
		}
	}
}
