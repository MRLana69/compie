namespace SYBO.Subway.Analytics
{
	public class NewProfileCreatedDataEvent : AnalyticsDataEvent
	{
		private const string UserID = "user_id";

		public NewProfileCreatedDataEvent()
			: base(null)
		{
		}

		public NewProfileCreatedDataEvent Configure(string id)
		{
			return null;
		}
	}
}
