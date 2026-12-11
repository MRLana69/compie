using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Subway.Meta
{
	public class ProfilePrioritizedProvider
	{
		private ProfileProvider[] _loaders;

		public ProfilePrioritizedProvider(ProfileProvider[] loaders)
		{
		}

		public Task<ProfileModel> LoadAndMigrate(CancellationToken ct)
		{
			return null;
		}

		public Task<ProfileProvider> Load(CancellationToken ct)
		{
			return null;
		}
	}
}
