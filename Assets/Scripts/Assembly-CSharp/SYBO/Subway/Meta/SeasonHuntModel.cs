using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class SeasonHuntModel : ModelBase
	{
		public const string FilePath = "season_hunt.json";

		[DataMember]
		public int CollectedTokens;

		[DataMember]
		public string CurrentTimeSlotId;

		[DataMember]
		public List<SeasonHuntRewardState> Rewards;

		[DataMember]
		public bool ShownNewSeasonPopup;

		[DataMember]
		public int LastUnlockedTierSeen;

		[DataMember]
		public bool HasClaimedFirstSeasonHuntReward;

		[DataMember]
		public DateTime UnlockedRewardTime;

		public override string Identifier => null;

		public override string FileName => null;

		public int RewardCount => 0;

		public void AddTokens(int value)
		{
		}

		public void SetRewardClaimed()
		{
		}

		public void SetLastUnlockedTierSeen(int value)
		{
		}

		public void SetNewActiveSeasonHunt(string seasonHuntId)
		{
		}

		public void AddOrModifyReward(int tierIndex, SeasonRewardStatus status, int numRewards = 1)
		{
		}

		public void AddReward(int tierIndex, SeasonRewardStatus status, int numRewards = 1)
		{
		}

		public void ModifyReward(int tierIndex, SeasonRewardStatus status)
		{
		}

		public bool HasRewardStateForTier(int tier)
		{
			return false;
		}

		public SeasonHuntRewardState GetRewardForTier(int tier)
		{
			return null;
		}

		public int GetLastRewardIndexWith(SeasonRewardStatus status)
		{
			return 0;
		}

		public void EnsureRewardsConsistency()
		{
		}

		public void SetNewSeasonPopupShown()
		{
		}

		public void SortRewards()
		{
		}

		public void MarkRewardsAsUnlocked(DateTime nowTime)
		{
		}

		public void MarkAllRewardsAsClaimed()
		{
		}
	}
}
