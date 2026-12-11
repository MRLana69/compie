using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class LeaderboardsManager
	{
		private DateTime _nextUpdate;

		public Action<int> CollectedCoinsFromFriend;

		public void Initialize()
		{
		}

		private void HandleOnProfileLoaded(ProfileModel profile)
		{
		}

		private void HandleOnGameDataProcessed()
		{
		}

		public LeaderboardMetaPlayer GetNextMilestone(long runScore)
		{
			return null;
		}

		public void CollectFriendRun(FriendMetaPlayer friendMetaPlayer)
		{
		}

		private RewardItemData GetCollectReward()
		{
			return null;
		}

		public List<LeaderboardMetaPlayer> GetLeaderboardsPlayers(bool sorted = true)
		{
			return null;
		}

		public Task RefreshLeaderboards()
		{
			return null;
		}

		private Task DoLeaderboardDataUpdate()
		{
			return null;
		}

		public FriendMetaPlayer GetMe()
		{
			return null;
		}

		private List<LeaderboardMetaPlayer> GetDefaultLeaderboardEntries()
		{
			return null;
		}

		private void RefreshUpdateTime()
		{
		}

		public void GetRunMilestones(List<Milestone> milestones, int currentScore)
		{
		}
	}
}
