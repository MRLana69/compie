using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class SchedulerData
	{
		public TimeSlotData[] TimeSlots;

		public TimeSlotData[] EventBasedTimeSlots;

		public void RegisterReferences()
		{
		}

		private TimeSlotData[] GetTimeSlots()
		{
			return null;
		}

		private TimeSlotData[] GetEventTimeSlots()
		{
			return null;
		}

		public TimeSlotData GetTimeSlotData(string ID)
		{
			return null;
		}

		public TimeSlotData GetEventBasedTimeSlotData(string ID)
		{
			return null;
		}
	}
}
