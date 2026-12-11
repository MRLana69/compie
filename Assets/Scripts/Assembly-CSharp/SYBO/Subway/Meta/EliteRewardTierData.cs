using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class EliteRewardTierData : RewardTierData
	{
		[DataMember]
		[IgnoreIfDefault]
		public string Label;
	}
}
