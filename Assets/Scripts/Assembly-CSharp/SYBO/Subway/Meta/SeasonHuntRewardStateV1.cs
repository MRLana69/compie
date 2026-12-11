using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class SeasonHuntRewardStateV1
	{
		[DataMember]
		public int TierIndex;

		[DataMember]
		public SeasonRewardStatus MainRewardsStatus;
	}
}
