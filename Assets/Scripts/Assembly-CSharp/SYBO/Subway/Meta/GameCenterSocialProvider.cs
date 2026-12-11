using System;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Auth.GameCenter;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;
using UnityEngine.SocialPlatforms;

namespace SYBO.Subway.Meta
{
	public class GameCenterSocialProvider : SocialProvider
	{
		private const string TimesCancelledKey = "gameCenterTimesCancelled";

		private const int TimesAllowedCancel = 2;

		private string _userID;

		private int _timesCancelled;

		private bool _cancelledNow;

		private GameCenterAuthentication _authPlugin;

		private GameCenterCredentials _cachedCredentials;

		public override AuthProvider AuthProvider => default;

		public override string PrettySocialProviderID => null;

		public override bool IsAllowed => false;

		public override bool ProvidesFriends => false;

		public override string ProviderAccessToken => null;

		public GameCenterSocialProvider(Log logger)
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

		private Task<bool> LoadFriendsAsync()
		{
			return null;
		}

		private Task<IUserProfile> LoadUserAsync(string userId, CancellationToken cancellationToken)
		{
			return null;
		}
	}
}
