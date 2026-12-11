using System;
using System.Threading.Tasks;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public abstract class SocialProvider
	{
		protected Log _logger;

		protected bool _isConnected;

		public abstract AuthProvider AuthProvider { get; }

		public abstract string PrettySocialProviderID { get; }

		public abstract bool IsAllowed { get; }

		public abstract bool ProvidesFriends { get; }

		public abstract string ProviderAccessToken { get; }

		public abstract Task<bool> InitializeProviderAsync(bool consentGiven);

		public abstract Task<bool> ConnectToProvider();

		public abstract Task DisconnectFromProvider();

		public abstract Task<AuthProviderCredentials> GetAuthCredentials();

		public virtual bool IsConnected()
		{
			return false;
		}

		protected SocialProvider(Log logger)
		{
		}

		public abstract void ReportAchievementProgress(string achievementId, double progress, Action<bool> onReported);
	}
}
