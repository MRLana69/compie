namespace SYBO.Subway.Analytics
{
	public class InterstitialAdServedEvent : AnalyticsDataEvent
	{
		public InterstitialAdServedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string placementId, bool available)
		{
			return null;
		}
	}
}
