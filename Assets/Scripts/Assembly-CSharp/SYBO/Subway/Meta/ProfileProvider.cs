using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Subway.Meta
{
	public abstract class ProfileProvider
	{
		public abstract Task<ProfileModel> LoadAndMigrate(CancellationToken ct);

		public abstract Task<bool> Load(CancellationToken ct);

		public abstract Task<ProfileModel> Migrate(CancellationToken ct);

		public abstract Task Write(ModelBase model, CancellationToken ct);

		public abstract Task Write(ProfileModel profile, CancellationToken ct, ProfileOrigin origin);
	}
}
