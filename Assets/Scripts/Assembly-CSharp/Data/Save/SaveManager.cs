using System;
using System.Runtime.CompilerServices;
using AppRefresh;
using UnityEngine;

namespace Data.Save
{
	public static class SaveManager
	{
		private const string LOCAL_FILE = "local";

		private const string CLOUD_FILE_PREFIX = "cloud";

		private const string SAVE_FOLDER_NAME = "Save";

		private const string LAST_USED_KILOOTAG_KEY = "CloudSaveLastUsedKilooTag";

		private const string OLD_KILOOTAGS_KEY = "CloudSaveOldKilooTags";

		private static readonly string SAVE_PATH;

		private static readonly string LOCAL_FILE_PATH;

		private static SaveGame _activeSaveGame;

		private static bool _hasInited;

		[CompilerGenerated]
		private static Action m_saveGameChanged;

		[CompilerGenerated]
		private static Action<DataCorruptionType> m_saveGameCorrupted;

		[CompilerGenerated]
		private static Action<bool, bool> m_saveFileMigrated;

		[CompilerGenerated]
		private static Action m_accountSwitched;

		[CompilerGenerated]
		private static Action m_saveComplete;

		public static bool hasInited => false;

		public static event Action saveGameChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<DataCorruptionType> saveGameCorrupted
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action<bool, bool> saveFileMigrated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action accountSwitched
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action saveComplete
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		static SaveManager()
		{
		}

		private static void OnAppRefresh(RefreshType refreshType)
		{
		}

		private static string GetSavedKilooTag()
		{
			return null;
		}

		public static string GetOldKilooTags()
		{
			return null;
		}

		public static void Init()
		{
		}

		private static void SaveKilooTag(string s)
		{
		}

		public static string GetCurrentCloudFilename()
		{
			return null;
		}

		public static string GetCloudFolderFullPath()
		{
			return null;
		}

		public static string GetCloudFileFullPath(string kilooTag = "")
		{
			return null;
		}

		private static void SetupSaveGame(bool shouldRemigrate = false, string fakeTag = "")
		{
		}

		private static void StartAppRefreshIfReady()
		{
		}

		public static string GetKilooTag()
		{
			return null;
		}

		private static void MigrateCloudSaveFile(string oldPath, string newPath)
		{
		}

		private static void OnAuthenticated()
		{
		}

		private static void CreateSaveFolderIfNeeded(string basePath)
		{
		}

		public static void Inject<T>(DataManager<T> manager) where T : DataManager<T>, new()
		{
		}

		public static void Save()
		{
		}

		public static void Load()
		{
		}

		public static void DebugSaveGameChange(string fakeTag)
		{
		}

		public static void DeleteFolderDebug()
		{
		}

		public static void DeleteFilesDebug(bool deleteLocal = true, bool deleteCloud = true)
		{
		}

		private static void Log(string msg, UnityEngine.Object obj = null)
		{
		}

		private static void LogError(string msg, UnityEngine.Object obj = null)
		{
		}
	}
}
