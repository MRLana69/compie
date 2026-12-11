using SYBO.Core.Storage;
using SYBO.Tower;

namespace SYBO.Subway
{
	public class ClientManifestOverrideHandler
	{
		private const string StorageFolder = "tower";

		private const string StorageFilename = "manifestoverride";

		private ClientManifestOverride _clientManifestOverride;

		private FileStorage _persistentDataStorage;

		private string PersistentDataDirectory => null;

		private string StreamingAssetsRelativePath => null;

		private string StreamingAssetsFullPath => null;

		private FileStorage PersistentDataStorage => null;

		public ClientManifestOverride ClientManifestOverride => null;

		public ClientManifestOverride LoadOverride(bool forceReload = false)
		{
			return null;
		}

		public void SaveOverride(MutableClientManifestOverride mutableClientManifestOverride)
		{
		}

		public ClientManifest OverrideManifest(ClientManifest manifest)
		{
			return null;
		}
	}
}
