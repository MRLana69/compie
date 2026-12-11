using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyRemoteVersionedProvider : ProfileRemoteVersionedProvider
	{
		private ProfileLegacyState _preparedProfile;

		private ProfileLegacySerializer _serializer;

		private Log _logger;

		private ProfileLegacyModelMigrator _modelMigrator;

		public ProfileLegacyRemoteVersionedProvider(Log logger, ProfileLegacyModelMigrator modelMigrator)
		{
		}

		public override bool IsPrepared()
		{
			return false;
		}

		public override Task Load(string data)
		{
			return null;
		}

		public override Task<ProfileModel> Migrate()
		{
			return null;
		}
	}
}
