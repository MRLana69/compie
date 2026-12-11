using System;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TimeSlotData : IJsonKey
	{
		[JsonKey]
		public string ID;

		[EnumAsString]
		public TimeSlotType TimeSlotType;

		public DateTime StartTime;

		public int DurationInSeconds;

		public DateTime EndTime;

		public TimeRepetitionData RepetitionData;

		public string EventId;

		public string JsonKey => null;

		public TimeSpan Duration => default;
	}
}
