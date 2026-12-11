using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TimeRepetitionData
	{
		public DateTime RepeatUntil;

		[Required]
		[EnumAsString]
		public TimeRepetitionFrequency Frequency;

		[EnumAsString]
		public DayOfWeek WeekDay;

		public int DayInMonth;

		[EnumAsString]
		public WeekDayInMonth WeekDayInMonth;

		public int MaxOccurrences;
	}
}
