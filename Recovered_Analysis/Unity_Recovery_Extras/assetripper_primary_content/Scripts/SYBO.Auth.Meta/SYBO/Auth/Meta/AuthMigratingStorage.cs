using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public class AuthMigratingStorage : IAuthStorage
{
	private readonly Log _logger;

	private readonly IAuthStorage _sourcePrimary;

	private readonly IAuthStorage _sourceMigrateFrom;

	public AuthMigratingStorage(Log logger, IAuthStorage primary, IAuthStorage migrateFrom)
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
