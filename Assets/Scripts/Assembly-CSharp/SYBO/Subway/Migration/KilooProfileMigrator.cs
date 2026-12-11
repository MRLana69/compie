using System.Collections.Generic;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Migration
{
	public class KilooProfileMigrator
	{
		public static ProfileModel ToProfileModel(KilooCloudSave cloudSave)
		{
			return null;
		}

		private static void MigrateCurrency(ProfileModel profile, KilooCloudSave cloudSave)
		{
		}

		private static void MigrateWordHunt(ProfileModel profile, int streak)
		{
		}

		private static void MigratePowerupUpgrades(ProfileModel profile, Dictionary<string, int> upgrades)
		{
		}

		private static void MigrateCharacters(ProfileModel profile, string currentCharacterId, List<string> unlockedCharacters, Dictionary<string, int[]> unlockedOutfits, Dictionary<string, int> selectedOutfits, bool hasMadeIAP)
		{
		}

		private static void MigrateCharacter(OwnedCharacterState ownedCharacter, CharacterData characterData, int[] unlockedOutfits, int selectedOutfit)
		{
		}

		private static void MigrateBoards(ProfileModel profile, string currentBoardId, List<string> unlockedBoards, Dictionary<string, BoardThemeLevels> boardThemeData)
		{
		}

		private static void MigrateBoard(OwnedBoardEntry ownedBoard, BoardThemeLevels boardThemeLevels, Dictionary<string, string> specialMappings)
		{
		}

		private static void MigrateMissions(ProfileModel profile, int missionSetCompleted, int[] currentMissionProgress)
		{
		}

		private static void MigrateAchievements(ProfileModel profile, Dictionary<string, AwardProgress> awardsProgress, int[] statValues)
		{
		}

		private static void MigrateTrophies(ProfileModel profile, AwardProgress awardProgress, int[] statValues)
		{
		}

		private static int GetAchievementProgress(AchievementData achievementData, AwardProgress awardProgress, int[] statValues)
		{
			return 0;
		}

		private static void MigrateMysteryBoxesOpened(ProfileModel profile, int[] mysteryBoxesOpened)
		{
		}

		private static void MigratePurhasedBundles(ProfileModel profile, List<string> unlockedBoards, BundleTier lastPurchasedBundleTier)
		{
		}
	}
}
