using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class SeasonHuntRewardData
	{
		[Required]
		[DataMember]
		public RewardWithFallback[] TierRewards;

		[DataMember]
		public bool HasSpecialVisuals;

		[Required]
		[DataMember]
		public int TokensRequired;

		[NonSerialized]
		public int AvailableOnDay;
	}
}
