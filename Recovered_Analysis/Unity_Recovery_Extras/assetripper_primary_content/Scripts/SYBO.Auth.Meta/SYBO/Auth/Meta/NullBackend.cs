using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Auth.Meta;

public class NullBackend : IAuthBackend
{
	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Register(CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Refresh(AuthRefreshToken refreshToken, string fbAccessToken, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Refresh(AuthRefreshToken refreshToken, CancellationToken ct)
	{
		return null;
	}

	public Task<AuthUser> WhoAmI(AuthIdentityToken identityToken, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Login(AuthProviderCredentials credentials, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthIdentityToken)> Connect(AuthIdentityToken identityToken, AuthProviderCredentials credentials, CancellationToken ct)
	{
		return null;
	}

	public Task<(AuthUser, AuthIdentityToken)> Disconnect(AuthIdentityToken identityToken, AuthProvider provider, CancellationToken ct)
	{
		return null;
	}
}
