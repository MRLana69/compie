using System;
using System.Text;

namespace SYBO.Subway
{
	public static class TimeFormatter
	{
		private static readonly SimpleTimeData _prevData;

		private static readonly SimpleTimeData _curData;

		private static readonly StringBuilder _builder;

		private const string DaysKey = "ui.timer.days";

		private const string HoursKey = "ui.timer.hours";

		private const string MinutesKey = "ui.timer.minutes";

		private const string SecondsKeys = "ui.timer.seconds";

		private const string Space = " ";

		public static bool TryFormatTimeSimple(TimeSpan previous, TimeSpan current, out string result, SimpleTimeFormat format = SimpleTimeFormat.DaysHoursMinutes)
		{
			result = null;
			return false;
		}

		public static bool TryFormatTimeShowNumbers(TimeSpan previous, TimeSpan current, out string result, int showNumbers)
		{
			result = null;
			return false;
		}

		private static bool FormatFromDatas(out string result)
		{
			result = null;
			return false;
		}

		public static string FormatTimeSimple(TimeSpan span, SimpleTimeFormat format = SimpleTimeFormat.HoursMinutes)
		{
			return null;
		}

		public static string FormatTimeShowNumbers(TimeSpan span, int showNumbers)
		{
			return null;
		}

		private static string FormatTimeSimple(SimpleTimeData data)
		{
			return null;
		}
	}
}
