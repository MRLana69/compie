using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MegaReward
	{
		[DataMember]
		public int TotalClaimsToUnlock;

		[DataMember]
		public bool ExpirationUnlock;

		[DataMember]
		public RewardItemData[] MainRewardPool;

		[Required]
		[DataMember]
		public RewardItemData FallbackReward;
	}
}
