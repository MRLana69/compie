using System.Collections.Generic;
using Info;
using Missions;
using SYBO.Subway.Info;

namespace Data.Save
{
	public class MigrationSave : DataManager<MigrationSave>
	{
		private const char DATA_CHUNK_SEPARATOR = ';';

		private const char DATA_ASSIGNATION_SEPARATOR = '=';

		private const char DATA_VALUE_GROUP_SEPARATOR = ',';

		private const char DATA_VALUE_SEPARATOR = ':';

		private const char DATA_THEME_IDENTIFIER_SEPARATOR = '#';

		public static void MigrateUnlockedOutfits(Dictionary<Characters.CharacterId, int[]> migrateDict)
		{
		}

		public static void MigrateCharacters(int[] characterTokens)
		{
		}

		public static void MigrateBoards(string unlockedHoverboards)
		{
		}

		public static CollectCoinsDummy[] ParseDummyData(string rawData)
		{
			return null;
		}

		private static bool TryParseDummy(string rawDummyData, out CollectCoinsDummy dummy)
		{
			dummy = null;
			return false;
		}

		public static void SetPowerups(Dictionary<UpgradeType, int> powerups)
		{
		}

		public static void SetUpgrades(Dictionary<UpgradeType, int> upgrades)
		{
		}

		public static void MigratePendingRewards(string rewardsAsString)
		{
		}

		public static void MigrateBoardThemeData(string data)
		{
		}

		private static Dictionary<HoverboardThemes.ThemeIdentifier, BoardThemeData> GetCustomizationValues(string rawValues)
		{
			return null;
		}

		public static Dictionary<EarnCoinsData.Id, string> MigrateEarnCurrencyData(string rawList)
		{
			return null;
		}

		public static Dictionary<AwardId, PersistentAwardProgress> MigrateAwardProgress(string rawProgress)
		{
			return null;
		}

		private static PersistentAwardProgress ParseAwardProgress(string val)
		{
			return null;
		}
	}
}
