using System.Net.Http;
using SYBO.Core.Logging;
using SYBO.Subway.Services;

namespace SYBO.Subway.App
{
	public class AppServices
	{
		private static AppServices _instance;

		public MailBoxService MailBox;

		public IAPPurchasesService IAP;

		public ProfileService Profile;

		public PromoCodeService PromoCodes;

		public TopRunService TopRun;

		public FriendsService Friends;

		public DataProtectionService DataProtection;

		public ChallengesService Challenges;

		private Log _logger;

		private HttpClient _httpClient;

		public static AppServices Instance => null;

		public AppServiceBase[] AllServices => null;

		public void Initialize(HttpClient httpClient)
		{
		}

		public void SetupEndpoint(string endpoint)
		{
		}
	}
}
