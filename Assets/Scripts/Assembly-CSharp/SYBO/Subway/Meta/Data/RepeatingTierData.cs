using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class RepeatingTierData
	{
		[Required]
		[DataMember]
		public SeasonHuntRewardData[] FixedTiers;

		[Required]
		[DataMember]
		public SeasonHuntRewardData IncrementallyRepeatingTier;
	}
}
