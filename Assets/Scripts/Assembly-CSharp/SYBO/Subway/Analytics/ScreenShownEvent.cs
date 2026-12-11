namespace SYBO.Subway.Analytics
{
	public class ScreenShownEvent : AnalyticsDataEvent
	{
		private const string NextScreen = "next_screen";

		private const string PreviousScreen = "previous_screen";

		private const string PreviousScreenTimeMS = "previous_screen_time_msec";

		private const string PreviousScreenData = "previous_screen_data";

		private const string NextScreenData = "next_screen_data";

		public ScreenShownEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string nextScreen, int previousScreenTimeMS, string nextScreenData, string previousScreen)
		{
			return null;
		}
	}
}
