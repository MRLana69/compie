using System.Collections.Generic;

namespace Data.DebugUtil
{
	public static class SaveGameDebug
	{
		private static string _lastLoadedSave;

		private static string debugSaveDirectory => null;

		private static string gameSaveDirectory => null;

		private static string saveInfoPath => null;

		private static string externalSavePath => null;

		private static string actualSavePath => null;

		public static string lastLoadedSave
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		private static string tmpPlayerInfoPath => null;

		private static string tmpCloudPath => null;

		private static string tmpLocalPath => null;

		public static IEnumerable<string> GetPossibleSaves()
		{
			return null;
		}

		private static void CopySaveFiles(string from, string to)
		{
		}

		public static void SwitchSaveGame(string newSave)
		{
		}

		public static void StoreSaveGame(string saveFolder)
		{
		}

		public static void OpenDebugSaveDirectory()
		{
		}

		public static void OpenGameSaveDirectory()
		{
		}

		private static void Log(string msg)
		{
		}

		public static void ExportPlayerInfoToExternal()
		{
		}

		public static void ImportPlayerInfoFromExternal()
		{
		}

		public static void ExportToFiles()
		{
		}

		public static void ImportFromFiles()
		{
		}

		public static bool FilesExist()
		{
			return false;
		}

		public static void OpenFiles()
		{
		}
	}
}
