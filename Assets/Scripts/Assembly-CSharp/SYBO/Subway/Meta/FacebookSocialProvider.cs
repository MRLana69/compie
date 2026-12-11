using System;
using System.Threading.Tasks;
using SYBO.Auth.Facebook;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class FacebookSocialProvider : SocialProvider
	{
		private string[] FacebookSDKNeededPermissions;

		private FacebookAuthentication _authPlugin;

		public override AuthProvider AuthProvider => default;

		public override string PrettySocialProviderID => null;

		public override bool IsAllowed => false;

		public override bool ProvidesFriends => false;

		public override string ProviderAccessToken => null;

		private bool HasToken()
		{
			return false;
		}

		public override bool IsConnected()
		{
			return false;
		}

		public FacebookSocialProvider(Log logger)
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
