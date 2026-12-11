using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class ProfileRemoteProvider : ProfileProvider
	{
		private const int CurrentVersion = 2;

		private ProfileSerializer _serializer;

		private Dictionary<Type, ModelLocalStreamer> _streamers;

		private ProfileRemoteVersionedProvider _preparedProvider;

		private Dictionary<int, ProfileRemoteVersionedProvider> _versionedProviders;

		private ProfileHash _hash;

		private Log _logger;

		public ProfileRemoteProvider(ProfileSerializer serializer, Dictionary<Type, ModelLocalStreamer> streamers, ProfileLegacyModelMigrator legacyModelMigrator, Log logger, ProfileHash hash)
		{
		}

		private Task<ModelStoredData> GetStoredModel(ModelBase model, CancellationToken ct)
		{
			return null;
		}

		private Task<ModelStoredDataContainer> GetStoredModelContainer(ModelBase model, CancellationToken ct)
		{
			return null;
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

		public Task<ProfileModel> GenerateRemoteProfile(int version, string data, CancellationToken ct)
		{
			return null;
		}

		public Task<string> GenerateRemoteData(ProfileModel profile, CancellationToken ct)
		{
			return null;
		}

		public override Task Write(ProfileModel profile, CancellationToken ct, ProfileOrigin origin)
		{
			return null;
		}

		public bool IsPrepared()
		{
			return false;
		}
	}
}
