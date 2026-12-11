using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class ProfileRemoteProviderVersionDefault : ProfileRemoteVersionedProvider
	{
		private ProfileModel _preparedProfile;

		private Log _logger;

		private ProfileSerializer _serializer;

		private Dictionary<Type, ModelLocalStreamer> _streamers;

		public ProfileRemoteProviderVersionDefault(Log logger, ProfileSerializer serializer, Dictionary<Type, ModelLocalStreamer> streamers)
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

		private void AssignFromDictionary<T>(out T model, T defaultValue, Dictionary<string, ModelStoredData> dictionary) where T : ModelBase
		{
			model = null;
		}

		private ModelBase FromStoredData(Type type, ModelBase current, ModelStoredData storedData)
		{
			return null;
		}

		public override Task<ProfileModel> Migrate()
		{
			return null;
		}
	}
}
