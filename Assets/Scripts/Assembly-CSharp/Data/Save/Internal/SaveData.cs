using Kiloo.Common.Utility;
using UnityEngine;

namespace Data.Save.Internal
{
	public class SaveData<T> where T : DiskData, new()
	{
		private const string SECRET = "";

		private string _path;

		private T _diskData;

		private IBsonSerializer _serializer;

		private byte[] _lastSaved;

		public T diskData => null;

		public string debug_dataSerialized
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SaveData(string path)
		{
		}

		public SaveData(string path, T diskData)
		{
		}

		public void Save()
		{
		}

		private void SaveIfDirty()
		{
		}

		public void Load()
		{
		}

		public void ChangeSavePath(string newSavePath)
		{
		}

		public void Delete()
		{
		}

		private static void Log(string msg, Object obj = null)
		{
		}

		private static void LogError(string msg, Object obj = null)
		{
		}
	}
}
