using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Auth.Meta;

public class AuthCachingStorage : IAuthStorage
{
	private readonly IAuthStorage _storage;

	private AuthStoredIdentity? _identity;

	public AuthCachingStorage(IAuthStorage storage)
	{
	}

	public Task<AuthStoredIdentity> FetchIdentity(CancellationToken ct)
	{
		return null;
	}

	public Task StoreIdentity(AuthStoredIdentity identity, CancellationToken ct)
	{
		return null;
	}

	public Task Clear(CancellationToken ct)
	{
		return null;
	}
}
