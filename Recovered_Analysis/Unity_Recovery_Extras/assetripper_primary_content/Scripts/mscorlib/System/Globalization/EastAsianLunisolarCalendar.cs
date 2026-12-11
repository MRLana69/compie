namespace System.Globalization;

[Serializable]
public abstract class EastAsianLunisolarCalendar : Calendar
{
	internal static readonly int[] DaysToMonth365;

	internal static readonly int[] DaysToMonth366;

	internal abstract int MinCalendarYear { get; }

	internal abstract int MaxCalendarYear { get; }

	internal abstract EraInfo[] CalEraInfo { get; }

	internal abstract DateTime MinDate { get; }

	internal abstract DateTime MaxDate { get; }

	public override int TwoDigitYearMax => 0;

	internal abstract int GetYearInfo(int LunarYear, int Index);

	internal abstract int GetYear(int year, DateTime time);

	internal abstract int GetGregorianYear(int year, int era);

	internal int MinEraCalendarYear(int era)
	{
		return 0;
	}

	internal int MaxEraCalendarYear(int era)
	{
		return 0;
	}

	internal EastAsianLunisolarCalendar()
	{
	}

	internal void CheckTicksRange(long ticks)
	{
	}

	internal void CheckEraRange(int era)
	{
	}

	internal int CheckYearRange(int year, int era)
	{
		return 0;
	}

	internal int CheckYearMonthRange(int year, int month, int era)
	{
		return 0;
	}

	internal int InternalGetDaysInMonth(int year, int month)
	{
		return 0;
	}

	public override int GetDaysInMonth(int year, int month, int era)
	{
		return 0;
	}

	private static int GregorianIsLeapYear(int y)
	{
		return 0;
	}

	public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
	{
		return default;
	}

	internal void GregorianToLunar(int nSYear, int nSMonth, int nSDate, ref int nLYear, ref int nLMonth, ref int nLDate)
	{
	}

	internal bool LunarToGregorian(int nLYear, int nLMonth, int nLDate, ref int nSolarYear, ref int nSolarMonth, ref int nSolarDay)
	{
		return false;
	}

	internal void TimeToLunar(DateTime time, ref int year, ref int month, ref int day)
	{
	}

	public override int GetDayOfYear(DateTime time)
	{
		return 0;
	}

	public override int GetDayOfMonth(DateTime time)
	{
		return 0;
	}

	public override int GetDaysInYear(int year, int era)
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

	public override DayOfWeek GetDayOfWeek(DateTime time)
	{
		return DayOfWeek.Sunday;
	}

	public override int GetMonthsInYear(int year, int era)
	{
		return 0;
	}

	internal bool InternalIsLeapYear(int year)
	{
		return false;
	}

	public override bool IsLeapYear(int year, int era)
	{
		return false;
	}

	public override int ToFourDigitYear(int year)
	{
		return 0;
	}
}
