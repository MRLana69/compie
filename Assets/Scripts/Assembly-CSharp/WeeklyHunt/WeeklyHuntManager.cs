using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using UI.Screens.RewardManagement;

namespace WeeklyHunt
{
	public static class WeeklyHuntManager
	{
		private static bool _hasInited;

		public static bool canCollectAllTokensInOneRun;

		[CompilerGenerated]
		private static Action m_itemCountUpdated;

		private static Dictionary<int, WeeklyHuntData.WeeklyHuntPeriodData> huntPeriodData => null;

		public static event Action itemCountUpdated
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

		public static bool IsAnyPeriodActive()
		{
			return false;
		}

		public static bool IsHuntStillActive()
		{
			return false;
		}

		public static WeeklyHuntData.PeriodStatus GetPeriodStatus(WeeklyHuntData.PrizePeriodId period)
		{
			return WeeklyHuntData.PeriodStatus.Unstarted;
		}

		public static WeeklyHuntData.WeeklyHuntPeriodData GetPrizeDataForPeriod(WeeklyHuntData.PrizePeriodId period)
		{
			return null;
		}

		public static bool CanSpawnToken()
		{
			return false;
		}

		public static bool GetHiddenUntilUnlockedForPeriod(WeeklyHuntData.PrizePeriodId period)
		{
			return false;
		}

		private static List<CelebrationReward> GetRewardsForPeriod(WeeklyHuntData.PrizePeriodId period)
		{
			return null;
		}

		public static void ItemPickedUp()
		{
		}

		private static void InitIfNeeded()
		{
		}

		private static void OnRunStarted()
		{
		}

		private static void OnRunEnded()
		{
		}

		private static void OnWeekCompleted()
		{
		}

		public static bool IsBoardAwardedInCurrentPeriod(Boards.BoardId boardId)
		{
			return false;
		}

		public static int ItemsCollectedForBoardType(Boards.BoardId boardId)
		{
			return 0;
		}

		public static int ItemsToCollectForBoardType(Boards.BoardId boardId)
		{
			return 0;
		}

		public static WeeklyHuntData.PrizeData GetPrizeForPeriod(WeeklyHuntData.PrizePeriodId periodId)
		{
			return null;
		}

		public static WeeklyHuntData.WeeklyHuntPrize DeterminePrize(WeeklyHuntData.PrizeData prizeData)
		{
			return WeeklyHuntData.WeeklyHuntPrize.NotAvailable;
		}

		public static string GetPrizeTitle(WeeklyHuntData.PrizeData prizeData)
		{
			return null;
		}

		public static TimeSpan GetTimeLeftForActivePeriod()
		{
			return default;
		}

		public static DateTime GetEndTimeForActivePeriod()
		{
			return default;
		}
	}
}
