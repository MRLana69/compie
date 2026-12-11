using System;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public class DefaultAuthService
{
	private class InternalState
	{
		public readonly AuthState State;

		public readonly AuthUser User;

		public readonly AuthRefreshToken RefreshToken;

		public readonly AuthIdentityToken IdentityToken;

		public static InternalState None => null;

		public static InternalState Loaded(AuthUser user, AuthRefreshToken refreshToken, AuthIdentityToken identityToken)
		{
			return null;
		}

		public static InternalState Verified(AuthUser user, AuthRefreshToken refreshToken, AuthIdentityToken identityToken)
		{
			return null;
		}

		private InternalState(AuthState state, AuthUser user, AuthRefreshToken refreshToken, AuthIdentityToken identityToken)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}

	private readonly Log _log;

	private readonly IAuthClock _clock;

	private readonly IAuthBackend _backend;

	private readonly IAuthStorage _storage;

	private readonly TimeSpan _identityTTLMargin;

	private InternalState _identity;

	public AuthUser User => default;

	public DefaultAuthService(Log log, IAuthClock clock, IAuthStorage storage, IAuthBackend backend, TimeSpan identityTTLMargin)
	{
	}

	public Task Load(CancellationToken ct)
	{
		return null;
	}

	public Task Unload(CancellationToken ct)
	{
		return null;
	}

	public Task Delete(CancellationToken ct)
	{
		return null;
	}

	public Task<AuthIdentityToken> ProvideIdentityToken(CancellationToken ct)
	{
		return null;
	}

	public Task<AuthIdentityToken> RefreshIdentityToken(CancellationToken ct)
	{
		return null;
	}

	public Task<AuthIdentityToken> RefreshIdentityToken(string fbAccessToken, CancellationToken ct)
	{
		return null;
	}

	public Task Register(CancellationToken ct)
	{
		return null;
	}

	public Task LoginWithProvider(AuthProviderCredentials credentials, CancellationToken ct)
	{
		return null;
	}

	public Task ConnectProvider(AuthProviderCredentials credentials, CancellationToken ct)
	{
		return null;
	}

	public Task DisconnectProvider(AuthProvider provider, CancellationToken ct)
	{
		return null;
	}

	private Task Transition(InternalState identity, CancellationToken ct)
	{
		return null;
	}

	public Task<AuthUser> WhoAmI(CancellationToken ct)
	{
		return null;
	}
}
