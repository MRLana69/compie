using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Auth.Meta;

public interface IAuthStorage
{
	Task<AuthStoredIdentity> FetchIdentity(CancellationToken ct);

	Task StoreIdentity(AuthStoredIdentity identity, CancellationToken ct);

	Task Clear(CancellationToken ct);
}
