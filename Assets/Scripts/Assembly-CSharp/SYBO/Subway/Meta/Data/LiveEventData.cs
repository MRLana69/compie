using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LiveEventData
	{
		[Required]
		[DataMember]
		public string TimeSlotId;

		[DataMember]
		public string EventGroupId;

		[DataMember]
		public string NotificationText;

		[DataMember]
		public string DisplayNameKey;

		[DataMember]
		public string DescriptionKey;

		[DataMember]
		public SpawnSetData SpawnSetData;

		[DataMember]
		public LootTableOverride[] LootTableOverrides;

		[DataMember]
		public RecurringLiveEventData[] RecurringData;

		[DataMember]
		public MutatorData[] Mutators;

		public TimeSlotData TimeSlot => null;

		public RecurringLiveEventData GetRecurringData(int occurrenceIndex)
		{
			return null;
		}
	}
}
