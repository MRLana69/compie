using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TopRunBracketData
	{
		[Required]
		public string Bracket;

		[Required]
		public string Name;

		public int SortingOrder;

		[Required]
		[DataMember]
		public RewardWithFallback[] Rewards;
	}
}
