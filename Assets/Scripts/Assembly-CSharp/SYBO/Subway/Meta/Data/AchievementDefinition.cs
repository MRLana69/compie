using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data
{
	internal class AchievementDefinition
	{
		private const byte None = 0;

		private const byte Facebook = 2;

		private const byte SingleRun = 4;

		private const byte TimeBased = 8;

		private const byte Trophy = 16;

		private const byte KeepProgress = 32;

		private const byte Exact = 64;

		private static Dictionary<string, AchievementDefinition> _definitionsById;

		public static AchievementDefinition TrophySet1;

		public static AchievementDefinition TrophySet2;

		public static AchievementDefinition CoinsFromFriends;

		public static AchievementDefinition OwnCharacters;

		public static AchievementDefinition CompleteMissions;

		public static AchievementDefinition CompleteDailyInRow;

		public static AchievementDefinition OwnBoards;

		public static AchievementDefinition TopRunMedal;

		public static AchievementDefinition PickupPowerups;

		public static AchievementDefinition OwnOutfits;

		public static AchievementDefinition ScoreNoCoinsSingleRun;

		public static AchievementDefinition MissionsSingleRun;

		public static AchievementDefinition TopRunRank1;

		public static AchievementDefinition SneakersActive;

		public static AchievementDefinition PickupCoinsSingleRun;

		public static AchievementDefinition PickupKeys;

		public static AchievementDefinition OpenMysteryBoxes;

		public static AchievementDefinition TopRunBeatFriends;

		public static AchievementDefinition ScoreNoDodgeSingleRun;

		public static AchievementDefinition WordysComplete;

		public static AchievementDefinition WordysCompleteSingleEvent;

		public static AchievementDefinition Jackpots;

		public static AchievementDefinition OpenSuperMysteryBoxes;

		public static AchievementDefinition TopRunRank0;

		public static AchievementDefinition TopRunChampion;

		public static AchievementDefinition ScoreSingleLane;

		public static AchievementDefinition WatchAdForKeys;

		public string StringId;

		public int Attributes;

		public AchievementDefinition(string stringId, int attributes)
		{
		}

		public static AchievementDefinition Get(string id)
		{
			return null;
		}
	}
}
