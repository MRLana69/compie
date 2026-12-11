using System;

namespace SYBO.Subway
{
	internal class SimpleTimeData
	{
		private const long msPerDay = 86400000L;

		private const long msPerHour = 3600000L;

		private const long msPerMinute = 60000L;

		private const long msPerSecond = 1000L;

		public long Days;

		public long Hours;

		public long Minutes;

		public long Seconds;

		public void From(TimeSpan time, int showNumbers)
		{
		}

		public void From(TimeSpan time, SimpleTimeFormat format)
		{
		}
	}
}
