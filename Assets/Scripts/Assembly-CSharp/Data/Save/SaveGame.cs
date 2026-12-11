using System;
using Data.Save.Internal;

namespace Data.Save
{
	public class SaveGame
	{
		private const string DEBUG_SUFFIX = "_debug";

		private readonly SaveData<LocalData> _local;

		private readonly SaveData<CloudData> _cloud;

		private readonly SaveData<LocalDebugData> _localDebug;

		private readonly Action<DataCorruptionType> _onSaveGameCorrupted;

		public LocalData local => null;

		public CloudData cloud => null;

		public LocalDebugData localDebug => null;

		public SaveDataStrings debug_dataSerialized
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SaveGame(string localPath, string cloudPath, Action<DataCorruptionType> onSaveFileCorrupted)
		{
		}

		public void Save()
		{
		}

		public void Load()
		{
		}

		public void MigrateToCloud(string newCloudPath)
		{
		}

		private void TryLoad<T>(SaveData<T> data, DataCorruptionType dataCorruptionType) where T : DiskData, new()
		{
		}
	}
}
