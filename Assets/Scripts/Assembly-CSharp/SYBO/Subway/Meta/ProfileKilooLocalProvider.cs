using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Migration;

namespace SYBO.Subway.Meta
{
	public class ProfileKilooLocalProvider : ProfileProvider
	{
		private ProfileLocalProvider _localProvider;

		private string _fileName;

		private Log _logger;

		private KilooCloudSave _preparedProfile;

		public ProfileKilooLocalProvider(ProfileLocalProvider localProvider, Log logger)
		{
		}

		public override Task<ProfileModel> LoadAndMigrate(CancellationToken ct)
		{
			return null;
		}

		public override Task<bool> Load(CancellationToken ct)
		{
			return null;
		}

		public override Task<ProfileModel> Migrate(CancellationToken ct)
		{
			return null;
		}

		public override Task Write(ModelBase model, CancellationToken ct)
		{
			return null;
		}

		public override Task Write(ProfileModel profile, CancellationToken ct, ProfileOrigin origin)
		{
			return null;
		}

		public void Delete()
		{
		}

		public bool HasData()
		{
			return false;
		}
	}
}
