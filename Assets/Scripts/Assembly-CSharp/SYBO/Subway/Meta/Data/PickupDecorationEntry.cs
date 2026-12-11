using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class PickupDecorationEntry
	{
		[Required]
		[DataMember]
		public string PickupId;

		[Required]
		[DataMember]
		public string TimeSlotId;

		[Required]
		[DataMember]
		public float ActivationChance;

		public TimeSlotData TimeSlot => null;
	}
}
