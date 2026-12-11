using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class SeasonPartData
	{
		[DataMember]
		[Required]
		public int TotalTokens;

		[Required]
		[DataMember]
		public SeasonHuntRewardData[] Rewards;
	}
}
