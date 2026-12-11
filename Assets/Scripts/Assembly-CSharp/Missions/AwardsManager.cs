using System.Collections.Generic;
using AppRefresh;

namespace Missions
{
	public class AwardsManager
	{
		private static AwardsManager _instance;

		private List<Award> _listAwards;

		private static bool _hasInited;

		public static AwardsManager instance => null;

		private AwardsManager()
		{
		}

		private void OnHasRefreshed(RefreshType refreshType)
		{
		}

		private void UpdateTheNewStatusForTheAwardsOnCleanInstall()
		{
		}

		public void InitAwards()
		{
		}

		private void InitAwardsIfNeeded()
		{
		}

		private void OnMissionStateChanged(Award award)
		{
		}

		private void SaveAwardProgress(Award award)
		{
		}

		private void SaveAllAwards()
		{
		}

		public List<Award> GetAwardsForState(AwardState state)
		{
			return null;
		}

		public List<Award> GetSortedListAwards(out bool containsCollectibleAwards)
		{
			containsCollectibleAwards = default;
			return null;
		}

		public int GetNumberOfNewVisibleAwards()
		{
			return 0;
		}

		public int GetTotalAwardTiers()
		{
			return 0;
		}

		public int GetTotalCompletedTiers()
		{
			return 0;
		}

		public float GetAwardsPercentageComplete()
		{
			return 0f;
		}

		public int GetNumberOfFinishedAwardsExactTier(AwardTierType awardTierType)
		{
			return 0;
		}

		private bool ShouldInsertAwardToList(Award award)
		{
			return false;
		}

		private int SortAwardByDate(Award a, Award b)
		{
			return 0;
		}

		public Award GetAwardForId(AwardId id)
		{
			return null;
		}

		public bool ShouldSpawnOldTrophyForStat(Stat stat)
		{
			return false;
		}
	}
}
