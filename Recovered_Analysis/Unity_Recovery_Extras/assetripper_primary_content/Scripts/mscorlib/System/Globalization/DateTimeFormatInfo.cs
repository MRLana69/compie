using System.Collections;
using System.Runtime.Serialization;

namespace System.Globalization;

[Serializable]
public sealed class DateTimeFormatInfo : ICloneable, IFormatProvider
{
	private static DateTimeFormatInfo invariantInfo;

	[NonSerialized]
	private CultureData m_cultureData;

	[OptionalField]
	internal string m_name;

	[NonSerialized]
	private string m_langName;

	[NonSerialized]
	private CompareInfo m_compareInfo;

	[NonSerialized]
	private CultureInfo m_cultureInfo;

	internal string amDesignator;

	internal string pmDesignator;

	[OptionalField]
	internal string dateSeparator;

	[OptionalField]
	internal string generalShortTimePattern;

	[OptionalField]
	internal string generalLongTimePattern;

	[OptionalField]
	internal string timeSeparator;

	internal string monthDayPattern;

	[OptionalField]
	internal string dateTimeOffsetPattern;

	internal const string rfc1123Pattern = "ddd, dd MMM yyyy HH':'mm':'ss 'GMT'";

	internal const string sortableDateTimePattern = "yyyy'-'MM'-'dd'T'HH':'mm':'ss";

	internal const string universalSortableDateTimePattern = "yyyy'-'MM'-'dd HH':'mm':'ss'Z'";

	internal Calendar calendar;

	internal int firstDayOfWeek;

	internal int calendarWeekRule;

	[NonSerialized]
	[OptionalField]
	internal string fullDateTimePattern;

	internal string[] abbreviatedDayNames;

	[OptionalField]
	internal string[] m_superShortDayNames;

	internal string[] dayNames;

	internal string[] abbreviatedMonthNames;

	internal string[] monthNames;

	[OptionalField]
	internal string[] genitiveMonthNames;

	[OptionalField]
	internal string[] m_genitiveAbbreviatedMonthNames;

	[OptionalField]
	internal string[] leapYearMonthNames;

	internal string longDatePattern;

	internal string shortDatePattern;

	internal string yearMonthPattern;

	internal string longTimePattern;

	internal string shortTimePattern;

	[OptionalField]
	private string[] allYearMonthPatterns;

	internal string[] allShortDatePatterns;

	internal string[] allLongDatePatterns;

	internal string[] allShortTimePatterns;

	internal string[] allLongTimePatterns;

	internal string[] m_eraNames;

	internal string[] m_abbrevEraNames;

	internal string[] m_abbrevEnglishEraNames;

	internal int[] optionalCalendars;

	private const int DEFAULT_ALL_DATETIMES_SIZE = 132;

	internal bool m_isReadOnly;

	[OptionalField]
	internal DateTimeFormatFlags formatFlags;

	internal static bool preferExistingTokens;

	[OptionalField]
	private int CultureID;

	[OptionalField]
	private bool m_useUserOverride;

	[OptionalField]
	private bool bUseCalendarInfo;

	[OptionalField]
	private int nDataItem;

	[OptionalField]
	internal bool m_isDefaultCalendar;

	[OptionalField]
	private static Hashtable s_calendarNativeNames;

	[OptionalField]
	internal string[] m_dateWords;

	[NonSerialized]
	private string m_fullTimeSpanPositivePattern;

	[NonSerialized]
	private string m_fullTimeSpanNegativePattern;

	internal const DateTimeStyles InvalidDateTimeStyles = ~(DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeLocal | DateTimeStyles.AssumeUniversal | DateTimeStyles.RoundtripKind);

	[NonSerialized]
	private TokenHashValue[] m_dtfiTokenHash;

	private const int TOKEN_HASH_SIZE = 199;

	private const int SECOND_PRIME = 197;

	private const string dateSeparatorOrTimeZoneOffset = "-";

	private const string invariantDateSeparator = "/";

	private const string invariantTimeSeparator = ":";

	internal const string IgnorablePeriod = ".";

	internal const string IgnorableComma = ",";

	internal const string CJKYearSuff = "\ufffd";

	internal const string CJKMonthSuff = "\ufffd";

	internal const string CJKDaySuff = "\ufffd";

	internal const string KoreanYearSuff = "\ufffd";

	internal const string KoreanMonthSuff = "\ufffd";

	internal const string KoreanDaySuff = "\ufffd";

	internal const string KoreanHourSuff = "\ufffd";

	internal const string KoreanMinuteSuff = "\ufffd";

	internal const string KoreanSecondSuff = "\ufffd";

	internal const string CJKHourSuff = "\ufffd";

	internal const string ChineseHourSuff = "\ufffd";

	internal const string CJKMinuteSuff = "\ufffd";

	internal const string CJKSecondSuff = "\ufffd";

	internal const string LocalTimeMark = "T";

	internal const string KoreanLangName = "ko";

	internal const string JapaneseLangName = "ja";

	internal const string EnglishLangName = "en";

	private static DateTimeFormatInfo s_jajpDTFI;

	private static DateTimeFormatInfo s_zhtwDTFI;

	private string CultureName => null;

	private CultureInfo Culture => null;

	private string LanguageName => null;

	public static DateTimeFormatInfo InvariantInfo => null;

	public static DateTimeFormatInfo CurrentInfo => null;

	public string AMDesignator => null;

	public Calendar Calendar
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private int[] OptionalCalendars => null;

	internal string[] EraNames => null;

	internal string[] AbbreviatedEraNames => null;

	internal string[] AbbreviatedEnglishEraNames => null;

	public string DateSeparator => null;

	public string FullDateTimePattern => null;

	public string LongDatePattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string LongTimePattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string MonthDayPattern => null;

	public string PMDesignator => null;

	public string RFC1123Pattern => null;

	public string ShortDatePattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string ShortTimePattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string SortableDateTimePattern => null;

	internal string GeneralShortTimePattern => null;

	internal string GeneralLongTimePattern => null;

	internal string DateTimeOffsetPattern => null;

	public string TimeSeparator => null;

	public string UniversalSortableDateTimePattern => null;

	public string YearMonthPattern
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string[] AbbreviatedDayNames => null;

	public string[] DayNames => null;

	public string[] AbbreviatedMonthNames => null;

	public string[] MonthNames => null;

	internal bool HasSpacesInMonthNames => false;

	internal bool HasSpacesInDayNames => false;

	private string[] AllYearMonthPatterns => null;

	private string[] AllShortDatePatterns => null;

	private string[] AllShortTimePatterns => null;

	private string[] AllLongDatePatterns => null;

	private string[] AllLongTimePatterns => null;

	private string[] UnclonedYearMonthPatterns => null;

	private string[] UnclonedShortDatePatterns => null;

	private string[] UnclonedLongDatePatterns => null;

	private string[] UnclonedShortTimePatterns => null;

	private string[] UnclonedLongTimePatterns => null;

	public bool IsReadOnly => false;

	public string[] MonthGenitiveNames => null;

	internal string FullTimeSpanPositivePattern => null;

	internal string FullTimeSpanNegativePattern => null;

	internal CompareInfo CompareInfo => null;

	internal DateTimeFormatFlags FormatFlags => DateTimeFormatFlags.None;

	internal bool HasForceTwoDigitYears => false;

	internal bool HasYearMonthAdjustment => false;

	private static bool InitPreferExistingTokens()
	{
		return false;
	}

	private string[] internalGetAbbreviatedDayOfWeekNames()
	{
		return null;
	}

	private string[] internalGetDayOfWeekNames()
	{
		return null;
	}

	private string[] internalGetAbbreviatedMonthNames()
	{
		return null;
	}

	private string[] internalGetMonthNames()
	{
		return null;
	}

	public DateTimeFormatInfo()
	{
	}

	internal DateTimeFormatInfo(CultureData cultureData, Calendar cal)
	{
	}

	private void InitializeOverridableProperties(CultureData cultureData, int calendarID)
	{
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext ctx)
	{
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx)
	{
	}

	public static DateTimeFormatInfo GetInstance(IFormatProvider provider)
	{
		return null;
	}

	public object GetFormat(Type formatType)
	{
		return null;
	}

	public object Clone()
	{
		return null;
	}

	public string GetEraName(int era)
	{
		return null;
	}

	public string GetAbbreviatedEraName(int era)
	{
		return null;
	}

	internal string internalGetMonthName(int month, MonthNameStyles style, bool abbreviated)
	{
		return null;
	}

	private string[] internalGetGenitiveMonthNames(bool abbreviated)
	{
		return null;
	}

	internal string[] internalGetLeapYearMonthNames()
	{
		return null;
	}

	public string GetAbbreviatedDayName(DayOfWeek dayofweek)
	{
		return null;
	}

	private static string[] GetCombinedPatterns(string[] patterns1, string[] patterns2, string connectString)
	{
		return null;
	}

	public string[] GetAllDateTimePatterns(char format)
	{
		return null;
	}

	public string GetDayName(DayOfWeek dayofweek)
	{
		return null;
	}

	public string GetAbbreviatedMonthName(int month)
	{
		return null;
	}

	public string GetMonthName(int month)
	{
		return null;
	}

	private static string[] GetMergedPatterns(string[] patterns, string defaultPattern)
	{
		return null;
	}

	internal static void ValidateStyles(DateTimeStyles style, string parameterName)
	{
	}

	internal bool YearMonthAdjustment(ref int year, ref int month, bool parsedMonthName)
	{
		return false;
	}

	internal static DateTimeFormatInfo GetJapaneseCalendarDTFI()
	{
		return null;
	}

	internal static DateTimeFormatInfo GetTaiwanCalendarDTFI()
	{
		return null;
	}

	private void ClearTokenHashTable()
	{
	}

	internal TokenHashValue[] CreateTokenHashTable()
	{
		return null;
	}

	private void AddMonthNames(TokenHashValue[] temp, string monthPostfix)
	{
	}

	private static bool TryParseHebrewNumber(ref __DTString str, out bool badFormat, out int number)
	{
		badFormat = default;
		number = default;
		return false;
	}

	private static bool IsHebrewChar(char ch)
	{
		return false;
	}

	internal bool Tokenize(TokenType TokenMask, out TokenType tokenType, out int tokenValue, ref __DTString str)
	{
		tokenType = default;
		tokenValue = default;
		return false;
	}

	private void InsertAtCurrentHashNode(TokenHashValue[] hashTable, string str, char ch, TokenType tokenType, int tokenValue, int pos, int hashcode, int hashProbe)
	{
	}

	private void InsertHash(TokenHashValue[] hashTable, string str, TokenType tokenType, int tokenValue)
	{
	}
}
