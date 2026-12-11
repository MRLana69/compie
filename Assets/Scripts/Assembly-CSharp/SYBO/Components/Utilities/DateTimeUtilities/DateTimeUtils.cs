using System;

namespace SYBO.Components.Utilities.DateTimeUtilities
{
	public static class DateTimeUtils
	{
		private enum Months
		{
			Jan = 1,
			Feb = 2,
			Mar = 3,
			Apr = 4,
			May = 5,
			Jun = 6,
			Jul = 7,
			Aug = 8,
			Sep = 9,
			Oct = 10,
			Nov = 11,
			Dec = 12
		}

		private static readonly char[] RFC3339SplitSymbols;

		private static readonly char[] RFC822SplitSymbols;

		public const int TicksPerSecond = 10000000;

		public const int TicksPerMillisecond = 10000;

		public const int NanosecondsPerTicks = 100;

		public static readonly DateTime FallbackDateTime;

		public static double TotalSecondsSinceEpoch()
		{
			return 0.0;
		}

		public static bool TryParseRFC3339(string timestamp, out DateTime parsedDateTime)
		{
			parsedDateTime = default;
			return false;
		}

		public static string ToStringRFC3339(DateTime time)
		{
			return null;
		}

		public static bool TryParseRFC822(string timestamp, out DateTime parsedDateTime)
		{
			parsedDateTime = default;
			return false;
		}
	}
}
