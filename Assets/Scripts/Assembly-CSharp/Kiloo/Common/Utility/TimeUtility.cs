using System;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class TimeUtility
	{
		public static readonly DateTime epoch;

		[Pure]
		public static long ToUnixTime(this DateTime time)
		{
			return 0L;
		}

		[Pure]
		public static DateTime FromUnixTime(long unixtime)
		{
			return default;
		}

		[Pure]
		public static string ToJSON(this DateTime value)
		{
			return null;
		}

		[Pure]
		public static string ToSortableNumber(this DateTime value)
		{
			return null;
		}

		[Pure]
		public static bool TryParseSortableNumber(string str, out DateTime result)
		{
			result = default;
			return false;
		}

		[Pure]
		public static string ToRFC1123(this DateTime value)
		{
			return null;
		}

		[Pure]
		public static bool TryParseRFC1123(string str, out DateTime result)
		{
			result = default;
			return false;
		}

		[Pure]
		public static long RFC1123StringToUnixTime(string str)
		{
			return 0L;
		}

		[Pure]
		public static TimeSpan GetCurrentTimeZoneUTCOffset(this DateTime time)
		{
			return default;
		}

		[Pure]
		public static DateTimeOffset Trim(this DateTimeOffset time, long ticks)
		{
			return default;
		}

		[Pure]
		public static DateTimeOffset TrimToWholeSeconds(this DateTimeOffset time)
		{
			return default;
		}

		[Pure]
		public static DateTimeOffset TrimToWholeMilliSeconds(this DateTimeOffset time)
		{
			return default;
		}

		[Pure]
		public static DateTime Trim(this DateTime time, long ticks)
		{
			return default;
		}

		[Pure]
		public static DateTime TrimToWholeSeconds(this DateTime time)
		{
			return default;
		}

		[Pure]
		public static DateTime TrimToWholeMilliSeconds(this DateTime time)
		{
			return default;
		}
	}
}
