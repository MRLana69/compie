using System.Threading.Tasks;

namespace SYBO.Subway.Meta
{
	public abstract class ProfileRemoteVersionedProvider
	{
		public abstract bool IsPrepared();

		public abstract Task Load(string data);

		public abstract Task<ProfileModel> Migrate();
	}
}
