using System;

namespace SYBO.Subway
{
	[Flags]
	public enum SimpleTimeFormat
	{
		None = 0,
		Days = 1,
		Hours = 2,
		Minutes = 4,
		Seconds = 8,
		HoursMinutes = Hours | Minutes,
		DaysHours = Days | Hours,
		DaysHoursMinutes = HoursMinutes | Days
	}
}
