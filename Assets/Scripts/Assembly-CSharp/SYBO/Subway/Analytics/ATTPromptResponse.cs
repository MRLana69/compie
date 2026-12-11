using SYBO.Ads.Authorization;

namespace SYBO.Subway.Analytics
{
	public class ATTPromptResponse : AnalyticsDataEvent
	{
		private const string Outcome = "outcome";

		public ATTPromptResponse()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(ATTrackingManagerAuthorizationStatus status)
		{
			return null;
		}
	}
}
