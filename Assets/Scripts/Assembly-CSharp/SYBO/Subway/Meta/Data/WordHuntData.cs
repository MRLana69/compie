using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class WordHuntData
	{
		[DataMember]
		[Required]
		public string TimeSlotId;

		[Required]
		[DataMember]
		public string[] Words;

		[DataMember]
		[Required]
		public RewardItemData[] RewardProgression;

		public TimeSlotData TimeSlot => null;
	}
}
