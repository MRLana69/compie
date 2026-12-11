namespace SYBO.Subway.App
{
	public class AppNativeStoreManager
	{
		private const string TermsOfService = "https://sybogames.com/terms-of-service/";

		private const string PrivacyPolicy = "https://sybogames.com/privacy-policy/";

		private const string Support = "https://sybo.zendesk.com/";

		private AbstractStoreImplementation _implementation;

		public string GetTermsAndConditionsUrl()
		{
			return null;
		}

		public string GetPrivacyPolicyUrl()
		{
			return null;
		}

		public string GetSupportUrl()
		{
			return null;
		}

		public void OpenStore()
		{
		}

		public void OpenForReview()
		{
		}
	}
}
