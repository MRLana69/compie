using UnityEngine;

namespace SYBO.Subway.App
{
	public class AppCore
	{
		private static AppCore _instance;

		public static string DeviceName;

		public static string Version;

		public static string Platform;

		public AppStorageSpace StorageSpace;

		public AppLanguage Language;

		public AppNativeDialog NativeDialog;

		public AppNativeStoreManager NativeStoreManager;

		public AppUserAttribution UserAttribution;

		private AppNetwork _network;

		private AppTime _time;

		public AppLifeCycle LifeCycle;

		private static string _persistentPath;

		private static string _streamingAssetsPath;

		private static string _tempCachePath;

		private static string _dataPath;

		public static AppCore Instance => null;

		public static AppTime Time => null;

		public static AppNetwork Network => null;

		public static string PersistentPath => null;

		public static string StreamingAssetsPath => null;

		public static string TempCachePath => null;

		public static string DataPath => null;

		private AppCore()
		{
		}

		private void OnNetworkChanged(bool status)
		{
		}

		public void Initialize(GameObject gameObject)
		{
		}
	}
}
