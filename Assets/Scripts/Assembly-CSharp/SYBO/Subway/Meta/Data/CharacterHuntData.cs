using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CharacterHuntData
	{
		[DataMember]
		public List<CharacterSetData> Sets;

		[DataMember]
		public CharacterSetData FillerSet;

		[Required]
		[DataMember]
		public RewardItemData Reward;

		[Required]
		[DataMember]
		public Currency SkipCost;
	}
}
