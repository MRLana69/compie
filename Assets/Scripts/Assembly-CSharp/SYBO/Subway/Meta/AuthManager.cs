using System;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class AuthManager
	{
		private Log _logger;

		private DefaultAuthService _service;

		[CompilerGenerated]
		private Action<AuthProvider> m_OnProviderConnected;

		[CompilerGenerated]
		private Action<AuthProvider> m_OnProviderDisconnected;

		[CompilerGenerated]
		private Action<AuthProvider> m_OnProviderFailed;

		[CompilerGenerated]
		private Action m_OnAllProvidersDisconnected;

		private bool _hasBeenInitialized;

		public AuthSocialIntegration SocialIntegration { get; }

		public event Action<AuthProvider> OnProviderConnected
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<AuthProvider> OnProviderDisconnected
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<AuthProvider> OnProviderFailed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnAllProvidersDisconnected
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Initialize()
		{
		}

		public Task InitializeUser()
		{
			return null;
		}

		private void OnNetworkChanged(bool status)
		{
		}

		public void Setup(string endpoint, HttpClient client)
		{
		}

		public string GetUserId()
		{
			return null;
		}

		public AuthUserLink[] GetLinks()
		{
			return null;
		}

		public bool IsAllowToSyncToCloud()
		{
			return false;
		}

		public bool IsConnectedToAnyProvider()
		{
			return false;
		}

		public Task<AuthUser> WhoAmI(CancellationToken ct)
		{
			return null;
		}

		private Task LoadLocalIdentityToken(CancellationToken ct)
		{
			return null;
		}

		public Task<AuthIdentityToken> ProvideIdentityToken(CancellationToken ct)
		{
			return null;
		}

		public Task RefreshIdentityAfterExpiration()
		{
			return null;
		}

		public Task FetchWhoAmIInfo(bool forceRefresh)
		{
			return null;
		}

		public Task RefreshIdentityToken()
		{
			return null;
		}

		public Task RefreshIdentityToken(CancellationToken ct)
		{
			return null;
		}

		private Task Register(CancellationToken ct)
		{
			return null;
		}

		public Task<AuthConnectionResult> ConnectSocialProvider(AuthProvider authProvider, CancellationToken ct)
		{
			return null;
		}

		private Task<AuthConnectionResult> ConnectProvider(AuthProviderCredentials credentials, SocialProvider provider, CancellationToken ct)
		{
			return null;
		}

		private Task<AuthConnectionResult> ResolveProvidersConflict(AuthProviderCredentials credentials, CancellationToken ct)
		{
			return null;
		}

		public Task DisconnectProvider(AuthProvider authProvider, CancellationToken ct)
		{
			return null;
		}

		public Task DisconnectFromAllProviders(CancellationToken ct)
		{
			return null;
		}

		public bool IsConnectedToProvider(SocialProvider provider)
		{
			return false;
		}

		public bool HasLinkToProvider(AuthProvider authProvider)
		{
			return false;
		}

		public bool IsConnectedToProvider(AuthProvider authProvider)
		{
			return false;
		}

		public Task Delete(CancellationToken ct)
		{
			return null;
		}
	}
}
