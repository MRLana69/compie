using System;
using System.Threading.Tasks;
using SYBO.Auth.AppleSignIn;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class SignInWithAppleSocialProvider : SocialProvider
	{
		private const string UserIDKey = "SignInWithAppleUserID";

		private const string TokenKey = "SignInWithAppleUserToken";

		private string _userID;

		private string _idToken;

		private AppleSignInAuthentication _authPlugin;

		public override AuthProvider AuthProvider => default;

		public override string PrettySocialProviderID => null;

		public override bool IsAllowed => false;

		public override bool ProvidesFriends => false;

		public override string ProviderAccessToken => null;

		public SignInWithAppleSocialProvider(Log logger)
			: base(null)
		{
		}

		public override Task<bool> InitializeProviderAsync(bool consentGiven)
		{
			return null;
		}

		private Task ValidateCredentials()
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

		private void SetUserIdAndToken(string userID, string token)
		{
		}
	}
}
