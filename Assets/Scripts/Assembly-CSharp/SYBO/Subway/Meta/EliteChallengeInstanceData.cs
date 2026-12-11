using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data.Challenge;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class EliteChallengeInstanceData
	{
		[DataMember]
		public string Id;

		[DataMember]
		public string ReviveHint;

		[DataMember]
		public List<EliteRewardTierData> RewardTiers;

		[DataMember]
		public int UnlockingValue;

		[DataMember]
		public bool Unlocked;

		[DataMember]
		public bool Participating;

		[DataMember]
		public MilestoneDisplayData MilestoneDisplayData;

		public void UpdateEliteChallengeRewards(long score)
		{
		}

		public bool UnlockEliteReward(int tierIndex)
		{
			return false;
		}

		public EliteRewardTierData GetUnlockedTier()
		{
			return null;
		}

		public int GetUnlockedTierIndex()
		{
			return 0;
		}

		public int GetClaimedTierIndex()
		{
			return 0;
		}
	}
}
