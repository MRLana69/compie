using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class LiveEventInstance
	{
		public string EventId { get; set; }

		public LiveEventData Data { get; set; }

		public TimeSlotStatus TimeSlot { get; set; }

		public RecurringLiveEventData GetCurrentOccurrenceData()
		{
			return null;
		}
	}
}
