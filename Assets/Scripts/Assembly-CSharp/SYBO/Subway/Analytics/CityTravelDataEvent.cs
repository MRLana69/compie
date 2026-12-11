namespace SYBO.Subway.Analytics
{
	public class CityTravelDataEvent : AnalyticsDataEvent
	{
		private const string City = "city";

		private const string PreviousCity = "previous_city";

		private const string LoadingTime = "loading_time_elapsed";

		private const string LoadState = "load_state";

		public CityTravelDataEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(long loadingTimeMs, bool loadSuccess)
		{
			return null;
		}
	}
}
