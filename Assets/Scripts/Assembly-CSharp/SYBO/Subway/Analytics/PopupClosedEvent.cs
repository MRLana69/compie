using SYBO.Components.UI;

namespace SYBO.Subway.Analytics
{
	public class PopupClosedEvent : AnalyticsDataEvent
	{
		public const string ActionDismiss = "Dismiss";

		public const string ActionClaim = "Claim";

		public const string ActionTimedOut = "TimedOut";

		public const string ActionDoubleUp = "DoubleUp";

		private const string Action = "action";

		public PopupClosedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string popupId, ViewConfig viewConfig, string action)
		{
			return null;
		}
	}
}
