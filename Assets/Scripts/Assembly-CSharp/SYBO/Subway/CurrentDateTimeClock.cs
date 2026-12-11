using System;

namespace SYBO.Subway
{
	public class CurrentDateTimeClock : IDateTimeClock
	{
		private int _nowCacheTicks;

		private DateTime _nowCache;

		public DateTime Now => default;

		public bool Compare(IDateTimeClock other)
		{
			return false;
		}
	}
}
