using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class DataConsentEvent : AnalyticsDataEvent
	{
		private const string Given = "Given";

		private const string Refused = "Refused";

		private const string NotAsked = "NotAsked";

		private const string Outcome = "outcome";

		public DataConsentEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(ConsentStatus outcome)
		{
			return null;
		}
	}
}
