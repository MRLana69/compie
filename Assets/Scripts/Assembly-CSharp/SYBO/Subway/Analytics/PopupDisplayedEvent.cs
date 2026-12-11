using SYBO.Components.UI;

namespace SYBO.Subway.Analytics
{
	public class PopupDisplayedEvent : AnalyticsDataEvent
	{
		public PopupDisplayedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string popupId, ViewConfig viewConfig)
		{
			return null;
		}
	}
}
