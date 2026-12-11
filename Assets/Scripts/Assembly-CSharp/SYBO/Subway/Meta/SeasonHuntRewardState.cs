using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class SeasonHuntRewardState
	{
		[DataMember]
		public int TierIndex;

		[DataMember]
		public List<SeasonRewardStatus> MainRewardsStatus;

		public bool IsClaimed => false;

		public bool IsUnlocked => false;

		public bool StatusEqual(SeasonRewardStatus other)
		{
			return false;
		}

		public bool StatusEqual(SeasonRewardStatus[] other)
		{
			return false;
		}

		public void SetStatus(SeasonRewardStatus status)
		{
		}

		public void ValidateRewardsStatus(int count)
		{
		}
	}
}
