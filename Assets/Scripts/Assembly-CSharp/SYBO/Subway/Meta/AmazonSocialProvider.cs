using System;
using System.Threading.Tasks;
using SYBO.Auth.Amazon;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class AmazonSocialProvider : SocialProvider
	{
		private string _authToken;

		private string _userId;

		private AmazonAuthentication _authPlugin;

		public override AuthProvider AuthProvider => default;

		public override string PrettySocialProviderID => null;

		public override bool IsAllowed => false;

		public override bool ProvidesFriends => false;

		public override string ProviderAccessToken => null;

		public AmazonSocialProvider(Log logger)
			: base(null)
		{
		}

		public override Task<bool> InitializeProviderAsync(bool consentGiven)
		{
			return null;
		}

		public override Task<bool> ConnectToProvider()
		{
			return null;
		}

		public override Task DisconnectFromProvider()
		{
			return null;
		}

		public override Task<AuthProviderCredentials> GetAuthCredentials()
		{
			return null;
		}

		public override void ReportAchievementProgress(string achievementId, double progress, Action<bool> onReported)
		{
		}
	}
}
