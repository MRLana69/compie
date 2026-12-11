using System;

namespace SYBO.Subway
{
	public class CustomDateTimeClock : IDateTimeClock
	{
		private const string DateTimeFormat = "dd/MM/yy HH:mm:ss";

		private long _initialMilliseconds;

		public DateTime Now => default;

		public DateTime StartingDateTime { get; }

		public DateTime ActualStartingDateTime { get; }

		public CustomDateTimeClock(DateTime startingDateTime, DateTime actualStartingDateTime)
		{
		}

		public CustomDateTimeClock(DateTime startingDateTime)
		{
		}

		public CustomDateTimeClock(CustomDateTimeClockData data)
		{
		}

		private long GetMillisecondsSinceStartup()
		{
			return 0L;
		}

		private long GetMilliseconds()
		{
			return 0L;
		}

		public bool Compare(IDateTimeClock other)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
