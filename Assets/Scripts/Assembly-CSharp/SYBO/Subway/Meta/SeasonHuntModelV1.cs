using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class SeasonHuntModelV1 : ModelBase
	{
		[DataMember]
		public int CollectedTokens;

		[DataMember]
		public string CurrentTimeSlotId;

		[DataMember]
		public List<SeasonHuntRewardStateV1> Rewards;

		[DataMember]
		public bool ShownNewSeasonPopup;

		[DataMember]
		public int LastUnlockedTierSeen;

		[DataMember]
		public bool HasClaimedFirstSeasonHuntReward;

		public override string Identifier => null;

		public override string FileName => null;

		public int RewardCount => 0;
	}
}
