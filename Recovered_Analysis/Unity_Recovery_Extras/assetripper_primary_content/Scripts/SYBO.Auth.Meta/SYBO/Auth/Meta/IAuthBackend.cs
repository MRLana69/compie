using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Auth.Meta;

public interface IAuthBackend
{
	Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Register(CancellationToken ct);

	Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Refresh(AuthRefreshToken refreshToken, CancellationToken ct);

	Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Refresh(AuthRefreshToken refreshToken, string fbAccessToken, CancellationToken ct);

	Task<AuthUser> WhoAmI(AuthIdentityToken identityToken, CancellationToken ct);

	Task<(AuthUser, AuthRefreshToken, AuthIdentityToken)> Login(AuthProviderCredentials credentials, CancellationToken ct);

	Task<(AuthUser, AuthIdentityToken)> Connect(AuthIdentityToken identityToken, AuthProviderCredentials credentials, CancellationToken ct);

	Task<(AuthUser, AuthIdentityToken)> Disconnect(AuthIdentityToken identityToken, AuthProvider provider, CancellationToken ct);
}
