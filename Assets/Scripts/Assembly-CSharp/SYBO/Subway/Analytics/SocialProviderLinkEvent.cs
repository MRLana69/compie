using SYBO.Auth.Meta;

namespace SYBO.Subway.Analytics
{
	public class SocialProviderLinkEvent : AnalyticsDataEvent
	{
		public const string AccountLinkedStatusDescription = "account_linked";

		public const string AccountUnlinkedStatusDescription = "account_unlinked";

		public const string LinkFailedStatusDescription = "linking_failed";

		private const string SocialProvider = "social_provider";

		private const string Status = "status";

		public SocialProviderLinkEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(AuthProvider provider, string status)
		{
			return null;
		}
	}
}
