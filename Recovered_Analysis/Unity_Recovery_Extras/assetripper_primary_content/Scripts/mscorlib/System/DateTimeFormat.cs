using System.Globalization;
using System.Text;

namespace System;

internal static class DateTimeFormat
{
	internal static readonly TimeSpan NullOffset;

	internal static char[] allStandardFormats;

	internal static string[] fixedNumberFormats;

	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len)
	{
	}

	internal static void FormatDigits(StringBuilder outputBuffer, int value, int len, bool overrideLengthLimit)
	{
	}

	private static void HebrewFormatDigits(StringBuilder outputBuffer, int digits)
	{
	}

	internal static int ParseRepeatPattern(string format, int pos, char patternChar)
	{
		return 0;
	}

	private static string FormatDayOfWeek(int dayOfWeek, int repeat, DateTimeFormatInfo dtfi)
	{
		return null;
	}

	private static string FormatMonth(int month, int repeatCount, DateTimeFormatInfo dtfi)
	{
		return null;
	}

	private static string FormatHebrewMonthName(DateTime time, int month, int repeatCount, DateTimeFormatInfo dtfi)
	{
		return null;
	}

	internal static int ParseQuoteString(string format, int pos, StringBuilder result)
	{
		return 0;
	}

	internal static int ParseNextChar(string format, int pos)
	{
		return 0;
	}

	private static bool IsUseGenitiveForm(string format, int index, int tokenLen, char patternToMatch)
	{
		return false;
	}

	private static string FormatCustomized(DateTime dateTime, string format, DateTimeFormatInfo dtfi, TimeSpan offset)
	{
		return null;
	}

	private static void FormatCustomizedTimeZone(DateTime dateTime, TimeSpan offset, string format, int tokenLen, bool timeOnly, StringBuilder result)
	{
	}

	private static void FormatCustomizedRoundripTimeZone(DateTime dateTime, TimeSpan offset, StringBuilder result)
	{
	}

	internal static string GetRealFormat(string format, DateTimeFormatInfo dtfi)
	{
		return null;
	}

	private static string ExpandPredefinedFormat(string format, ref DateTime dateTime, ref DateTimeFormatInfo dtfi, ref TimeSpan offset)
	{
		return null;
	}

	internal static string Format(DateTime dateTime, string format, DateTimeFormatInfo dtfi)
	{
		return null;
	}

	internal static string Format(DateTime dateTime, string format, DateTimeFormatInfo dtfi, TimeSpan offset)
	{
		return null;
	}

	internal static void InvalidFormatForLocal(string format, DateTime dateTime)
	{
	}

	internal static void InvalidFormatForUtc(string format, DateTime dateTime)
	{
	}
}
