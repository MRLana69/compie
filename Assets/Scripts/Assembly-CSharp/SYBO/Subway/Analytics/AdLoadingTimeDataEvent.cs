namespace SYBO.Subway.Analytics
{
	public class AdLoadingTimeDataEvent : AnalyticsDataEvent
	{
		private const string LoadingMs = "loading_ms";

		public AdLoadingTimeDataEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(long time)
		{
			return null;
		}
	}
}
