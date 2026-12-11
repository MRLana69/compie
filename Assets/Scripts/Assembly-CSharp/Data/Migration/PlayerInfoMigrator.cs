using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Info;
using JetBrains.Annotations;
using Kiloo.Common;

namespace Data.Migration
{
	public static class PlayerInfoMigrator
	{
		private class JsonObjectWrapper
		{
			private JsonObject _jsonObject;

			public static string lastLoadedKey { get; set; }

			public JsonObjectWrapper(JsonObject jsonObject)
			{
			}

			public T Get<T>([NotNull] string key, T defaultValue)
			{
				return default;
			}
		}

		private const string PLAYER_INFO_SECRET = "we12rtyuiklhgfdjerKJGHfvghyuhnjiokLJHl145rtyfghjvbn";

		private const int VERSION = 1;

		private static Key _lastKeyRead;

		private const string TOPRUN_FILENAME_MANAGER = "toprun_manager";

		private const string TOPRUN_FILENAME_PLAYER_IDS = "toprun_playerids";

		private const string TOPRUN_FILENAME_RANKS = "toprun_ranks";

		private const string TOPRUN_SALT = "GhgtrRFRfPLJhFDsWe#dEdrt5rfg56";

		private const string LAST_SEEN_BUNDLE_VERSION_KEY = "lastSeenBundleVersionKey";

		private const byte SOCIALDATA_VERSION = 2;

		private const string ADSYSTEM_FILE_SECRET = "KilooAdSystemInterstitialStatsSecret";

		private static string _lastInterstitialStatsKey;

		public static PlayerInfoData LoadPlayerInfoData()
		{
			return null;
		}

		public static void SavePlayerInfoData(PlayerInfoData playerInfoData)
		{
		}

		private static void LogMigrationFail(string lastKey, Exception exception)
		{
		}

		public static void Migrate()
		{
		}

		private static bool MigrateInventorySave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static bool MigratePowerups(Dictionary<PowerupTypeLegacy, int> upgradeAmounts)
		{
			return false;
		}

		private static bool MigrateUpgrades(Dictionary<PowerupTypeLegacy, int> upgradeTiers)
		{
			return false;
		}

		private static bool MigratePlayerSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static void MigrateStatistics(string s)
		{
		}

		private static void MigrateTopRunSave(Dictionary<Key, string> mainPlayerData, IDictionary manager, IDictionary playerIds, IDictionary ranks)
		{
		}

		private static object LoadTopRunJsonFile(string file)
		{
			return null;
		}

		private static void SaveTopRunJsonFile(string file, object json)
		{
		}

		private static void MigrateSocialSave(Dictionary<string, Friend.Status> socialData)
		{
		}

		private static string GetSocialDataSavePath()
		{
			return null;
		}

		private static Dictionary<string, Friend.Status> LoadSocialDataFile()
		{
			return null;
		}

		private static Dictionary<string, Friend.Status> ReadSocialData(Stream stream)
		{
			return null;
		}

		private static void SaveSocialDataFile(Dictionary<string, Friend.Status> friendStatus)
		{
		}

		private static void WriteSocialData(Stream stream, Dictionary<string, Friend.Status> friendStatus)
		{
		}

		private static string GetAdSystemFolderPath()
		{
			return null;
		}

		private static string GetAdSystemFilePath(string folderPath)
		{
			return null;
		}

		private static void SaveAdSystemDataFile(IDictionary<string, object> adSystemData)
		{
		}

		private static IDictionary<string, object> LoadAdSystemDataFile()
		{
			return null;
		}

		private static bool MigrateSyboAnalyticsSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static bool MigrateEventsSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static bool InterstitialStatsTryGetValueNotNull(IDictionary<string, object> dict, string key, out object obj)
		{
			obj = null;
			return false;
		}

		private static bool MigrateAdsSave(Dictionary<Key, string> mainPlayerData, IDictionary<string, object> adSystemData)
		{
			return false;
		}

		private static bool MigratePreferencesSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static bool MigrateAnalyticsSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static bool MigrateOnboardingSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		public static bool CanMigrate()
		{
			return false;
		}

		private static bool TryGetLoadPaths(out string path)
		{
			path = null;
			return false;
		}

		private static string GetSavePath()
		{
			return null;
		}

		private static bool MigrateUserSave(Dictionary<Key, string> mainPlayerData)
		{
			return false;
		}

		private static bool TryLoadString(Dictionary<Key, string> dict, Key key, out string stringToSet)
		{
			stringToSet = null;
			return false;
		}

		private static bool TryLoadInt(Dictionary<Key, string> dict, Key key, out int intToSet)
		{
			intToSet = default;
			return false;
		}

		private static bool TryLoadFloat(Dictionary<Key, string> dict, Key key, out float floatToSet)
		{
			floatToSet = default;
			return false;
		}

		private static bool TryLoadLong(Dictionary<Key, string> dict, Key key, out long longToSet)
		{
			longToSet = default;
			return false;
		}

		private static bool TryLoadBool(Dictionary<Key, string> dict, Key key, out bool boolToSet)
		{
			boolToSet = default;
			return false;
		}

		private static bool TryLoadDateTime(Dictionary<Key, string> dict, Key key, out DateTime valueToSet)
		{
			valueToSet = default;
			return false;
		}

		private static bool TryLoadEnum<T>(Dictionary<Key, string> dict, Key key, out T enumToSet)
		{
			enumToSet = default;
			return false;
		}

		private static int[] LoadIntArray(Dictionary<Key, string> dict, Key key, int[] defaultValue)
		{
			return null;
		}

		private static bool[] LoadBoolArray(Dictionary<Key, string> dict, Key key, bool[] defaultValue)
		{
			return null;
		}

		private static CharacterNameEventData DeserializeCharacterEventDataFromJson(string characterNameData)
		{
			return null;
		}

		private static Dictionary<UpgradeType, int> ConvertLegacyPowerupsToUpgrades(Dictionary<PowerupTypeLegacy, int> legacyPowerups)
		{
			return null;
		}
	}
}
