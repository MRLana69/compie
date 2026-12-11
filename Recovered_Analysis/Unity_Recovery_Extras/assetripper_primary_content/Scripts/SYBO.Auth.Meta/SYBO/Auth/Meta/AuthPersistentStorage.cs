using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Auth.Meta;

public class AuthPersistentStorage : IAuthStorage
{
	private readonly Log _logger;

	private readonly IStorage _storage;

	public AuthPersistentStorage(Log logger, IStorage storage)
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
