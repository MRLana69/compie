using System;
using System.Collections.Generic;
using AppRefresh;
using Info;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;

namespace WeeklyHunt
{
	public static class WeeklyHuntData
	{
		public enum WeeklyHuntPrize
		{
			NotAvailable = 0,
			Key = 1,
			SuperMysteryBox = 2,
			Hoverboard = 3,
			ScoreBooster = 4,
			Headstart = 5,
			ChristmasBoard = 6,
			RioBoard2 = 7,
			NorthpoleBoard2016 = 8,
			CherryBoard = 9,
			Coin = 10,
			TokenMysteryBox = 11,
			ChickyBoard = 12,
			EagleBoard = 13
		}

		public enum PrizePeriodId
		{
			None = 0,
			PeriodOne = 1,
			PeriodTwo = 2,
			PeriodThree = 3,
			PeriodFour = 4
		}

		public enum PeriodStatus
		{
			Unstarted = 0,
			Expired = 1,
			Current = 2
		}

		public class WeeklyHuntPeriodData
		{
			public int itemsToCollect;

			public int itemsCollected;

			public bool hiddenUntilUnlocked;

			public string periodTitle;

			public DateTime periodStartDate;

			public DateTime periodEndDate;

			public PrizeData mainPrize;

			public PrizeData alternativePrize;

			public bool hasAlternativePrize;
		}

		[Serializable]
		public class PrizeData
		{
			public int amount;

			public CelebrationRewardOrigin celebrationRewardOrigin;

			public CelebrationRewardType rewardType;

			public UpgradeType upgradeType;

			public Characters.CharacterId characterId;

			public Boards.BoardId boardId;

			public Trophies.Trophy trophyType;

			[NonSerialized]
			public WeeklyHuntPrize prizeTemplate;
		}

		public static bool hideLastPeriod;

		private static bool _hasInited;

		private const string DEBUG_TIME_OFFSET_PLAYER_PREFS_KEY = "WEEKLY_HUNT_TIME_OFFSET";

		private static Dictionary<int, WeeklyHuntPeriodData> _huntPeriodData;

		public static DateTime StartChallengeDateTime => default;

		public static Dictionary<int, WeeklyHuntPeriodData> GetHuntData()
		{
			return null;
		}

		private static void InitIfNeeded()
		{
		}

		private static void OnCloudSyncAppRefresh(RefreshType refreshType)
		{
		}

		private static void LoadProgressFromResources()
		{
		}

		private static bool ShouldResetChallengeData(string currentStartDate)
		{
			return false;
		}

		public static void SaveNewProgress(bool shouldStartNewProgress)
		{
		}

		private static bool GetNewAlternativePrizeStatusForPeriod(WeeklyHuntPeriodData currentPeriod)
		{
			return false;
		}

		public static bool IsAlternativeHuntPrizeActiveForPeriod(PrizePeriodId periodId)
		{
			return false;
		}

		private static void FlurryLogCurrentUpdatesWeeklyHuntPeriodProgress()
		{
		}

		private static void FlurryLogPreviousUpdatesWeeklyHuntPeriodProgress()
		{
		}

		private static void ApplyDebugTimeOffset()
		{
		}

		public static void DebugJumpToWeek(int period, int additionalOffset)
		{
		}

		public static void DebugSetProgress(int period, int progress)
		{
		}

		public static void DebugResetWeeklyHuntData()
		{
		}

		public static PrizePeriodId GetActivePeriod()
		{
			return PrizePeriodId.None;
		}
	}
}
