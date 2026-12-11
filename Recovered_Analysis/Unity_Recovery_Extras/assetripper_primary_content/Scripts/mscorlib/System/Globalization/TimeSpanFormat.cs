namespace System.Globalization;

internal static class TimeSpanFormat
{
	internal enum Pattern
	{
		None = 0,
		Minimum = 1,
		Full = 2
	}

	internal struct FormatLiterals
	{
		internal string AppCompatLiteral;

		internal int dd;

		internal int hh;

		internal int mm;

		internal int ss;

		internal int ff;

		private string[] literals;

		internal string Start => null;

		internal string DayHourSep => null;

		internal string HourMinuteSep => null;

		internal string MinuteSecondSep => null;

		internal string SecondFractionSep => null;

		internal string End => null;

		internal static FormatLiterals InitInvariant(bool isNegative)
		{
			return default;
		}

		internal void Init(string format, bool useInvariantFieldLengths)
		{
		}
	}

	internal static readonly FormatLiterals PositiveInvariantFormatLiterals;

	internal static readonly FormatLiterals NegativeInvariantFormatLiterals;

	private static string IntToString(int n, int digits)
	{
		return null;
	}

	internal static string Format(TimeSpan value, string format, IFormatProvider formatProvider)
	{
		return null;
	}

	private static string FormatStandard(TimeSpan value, bool isInvariant, string format, Pattern pattern)
	{
		return null;
	}

	internal static string FormatCustomized(TimeSpan value, string format, DateTimeFormatInfo dtfi)
	{
		return null;
	}
}
