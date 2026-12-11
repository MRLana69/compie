using System.Threading;
using System.Threading.Tasks;
using SYBO.Auth.Meta;
using SYBO.Core.Storage;

namespace SYBO.Subway.Meta
{
	public class LegacyAuthMigrationStorage : IAuthStorage
	{
		private const string AuthFile = "auth_storage.json";

		private FileStorage _storage;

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
}
