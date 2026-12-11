namespace SYBO.Subway.Analytics
{
	public class DataHandlingEvent : AnalyticsDataEvent
	{
		public const string TermsOfUse = "TermsOfUse";

		public const string PrivacyPolicy = "PrivacyPolicy";

		public const string Confirm = "Confirm";

		public const string Action = "action";

		public DataHandlingEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string action)
		{
			return null;
		}
	}
}
