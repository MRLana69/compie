using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyLocalProvider : ProfileProvider
	{
		private ProfileLegacyLocalStorage _storage;

		private ProfileLegacySerializer _serializer;

		private ProfileLocalProvider _localProvider;

		private Log _logger;

		private ProfileLegacy _preparedProfile;

		private ProfileLegacyModelMigrator _modelMigrator;

		public ProfileLegacyLocalProvider(ProfileLocalProvider localProvider, Log logger, ProfileLegacyModelMigrator modelMigrator)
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
