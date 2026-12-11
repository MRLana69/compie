using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class EliteRewardTier : RewardTier
	{
		[Required]
		[DataMember]
		public string Label;
	}
}
