using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Subway.Meta
{
	public class ProfileLocalProvider : ProfileProvider
	{
		private const string ProfileExistenceFlagFile = "profile_flag.json";

		private FileStorage _storage;

		private Dictionary<Type, ModelLocalStreamer> _streamers;

		private Log _logger;

		private ProfileModel _preparedProfile;

		public ProfileLocalProvider(FileStorage storage, Dictionary<Type, ModelLocalStreamer> streamers, Log logger)
		{
		}

		public override Task<bool> Load(CancellationToken ct)
		{
			return null;
		}

		public override Task<ProfileModel> Migrate(CancellationToken ct)
		{
			return null;
		}

		public override Task<ProfileModel> LoadAndMigrate(CancellationToken ct)
		{
			return null;
		}

		private void AssignFromDictionary<T>(out T model, T defaultValue, Dictionary<string, Task<ModelBase>> dictionary) where T : ModelBase
		{
			model = null;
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

		private Task WriteInner(ModelBase model, CancellationToken ct)
		{
			return null;
		}

		private Task WriteProfileFlag(CancellationToken ct, ProfileOrigin origin)
		{
			return null;
		}

		private Task<ModelBase> Read(Type type, ModelBase current, CancellationToken ct)
		{
			return null;
		}
	}
}
