namespace System.Globalization;

[Serializable]
public class JapaneseCalendar : Calendar
{
	internal static readonly DateTime calendarMinValue;

	internal static EraInfo[] japaneseEraInfo;

	internal static Calendar s_defaultInstance;

	internal GregorianCalendarHelper helper;

	public override DateTime MinSupportedDateTime => default;

	public override DateTime MaxSupportedDateTime => default;

	internal override int ID => 0;

	public override int[] Eras => null;

	public override int TwoDigitYearMax => 0;

	internal static EraInfo[] GetEraInfo()
	{
		return null;
	}

	private static EraInfo[] GetErasFromRegistry()
	{
		return null;
	}

	internal static Calendar GetDefaultInstance()
	{
		return null;
	}

	public override int GetDaysInMonth(int year, int month, int era)
	{
		return 0;
	}

	public override int GetDaysInYear(int year, int era)
	{
		return 0;
	}

	public override int GetDayOfMonth(DateTime time)
	{
		return 0;
	}

	public override DayOfWeek GetDayOfWeek(DateTime time)
	{
		return DayOfWeek.Sunday;
	}

	public override int GetDayOfYear(DateTime time)
	{
		return 0;
	}

	public override int GetMonthsInYear(int year, int era)
	{
		return 0;
	}

	public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
	{
		return 0;
	}

	public override int GetEra(DateTime time)
	{
		return 0;
	}

	public override int GetMonth(DateTime time)
	{
		return 0;
	}

	public override int GetYear(DateTime time)
	{
		return 0;
	}

	public override bool IsLeapYear(int year, int era)
	{
		return false;
	}

	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
	{
		return default;
	}

	public override int ToFourDigitYear(int year)
	{
		return 0;
	}

	internal static string[] EraNames()
	{
		return null;
	}

	internal static string[] AbbrevEraNames()
	{
		return null;
	}

	internal static string[] EnglishEraNames()
	{
		return null;
	}

	internal override bool IsValidYear(int year, int era)
	{
		return false;
	}
}
