using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Microsoft.Win32;

namespace System;

[Serializable]
public sealed class TimeZoneInfo : IEquatable<TimeZoneInfo>, ISerializable, IDeserializationCallback
{
	[Serializable]
	public sealed class AdjustmentRule : IEquatable<AdjustmentRule>, ISerializable, IDeserializationCallback
	{
		private DateTime m_dateStart;

		private DateTime m_dateEnd;

		private TimeSpan m_daylightDelta;

		private TransitionTime m_daylightTransitionStart;

		private TransitionTime m_daylightTransitionEnd;

		private TimeSpan m_baseUtcOffsetDelta;

		public DateTime DateStart => default;

		public DateTime DateEnd => default;

		public TimeSpan DaylightDelta => default;

		public TransitionTime DaylightTransitionStart => default;

		public TransitionTime DaylightTransitionEnd => default;

		public bool Equals(AdjustmentRule other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		private AdjustmentRule()
		{
		}

		public static AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd)
		{
			return null;
		}

		internal static AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta)
		{
			return null;
		}

		private static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TransitionTime daylightTransitionStart, TransitionTime daylightTransitionEnd)
		{
		}

		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		private AdjustmentRule(SerializationInfo info, StreamingContext context)
		{
		}
	}

	[Serializable]
	public struct TransitionTime : IEquatable<TransitionTime>, ISerializable, IDeserializationCallback
	{
		private DateTime m_timeOfDay = default;

		private byte m_month = 0;

		private byte m_week = 0;

		private byte m_day = 0;

		private DayOfWeek m_dayOfWeek = DayOfWeek.Sunday;

		private bool m_isFixedDateRule = false;

		public DateTime TimeOfDay => default;

		public int Month => 0;

		public int Week => 0;

		public int Day => 0;

		public DayOfWeek DayOfWeek => DayOfWeek.Sunday;

		public bool IsFixedDateRule => false;

		public override bool Equals(object obj)
		{
			return false;
		}

		public static bool operator !=(TransitionTime t1, TransitionTime t2)
		{
			return false;
		}

		public bool Equals(TransitionTime other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day)
		{
			return default;
		}

		public static TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, DayOfWeek dayOfWeek)
		{
			return default;
		}

		private static TransitionTime CreateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek, bool isFixedDateRule)
		{
			return default;
		}

		private static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek)
		{
		}

		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		private TransitionTime(SerializationInfo info, StreamingContext context)
		{
		}
	}

	internal struct SYSTEMTIME
	{
		internal ushort wYear;

		internal ushort wMonth;

		internal ushort wDayOfWeek;

		internal ushort wDay;

		internal ushort wHour;

		internal ushort wMinute;

		internal ushort wSecond;

		internal ushort wMilliseconds;
	}

	[StructLayout((LayoutKind)0, CharSet = CharSet.Unicode)]
	internal struct TIME_ZONE_INFORMATION
	{
		internal int Bias;

		internal string StandardName;

		internal SYSTEMTIME StandardDate;

		internal int StandardBias;

		internal string DaylightName;

		internal SYSTEMTIME DaylightDate;

		internal int DaylightBias;
	}

	[StructLayout((LayoutKind)0, CharSet = CharSet.Unicode)]
	internal struct DYNAMIC_TIME_ZONE_INFORMATION
	{
		internal TIME_ZONE_INFORMATION TZI;

		internal string TimeZoneKeyName;

		internal byte DynamicDaylightTimeDisabled;
	}

	private TimeSpan baseUtcOffset;

	private string daylightDisplayName;

	private string displayName;

	private string id;

	private static TimeZoneInfo local;

	private List<KeyValuePair<DateTime, TimeType>> transitions;

	private static bool readlinkNotFound;

	private string standardDisplayName;

	private bool supportsDaylightSavingTime;

	private static TimeZoneInfo utc;

	private static string timeZoneDirectory;

	private AdjustmentRule[] adjustmentRules;

	private static RegistryKey timeZoneKey;

	private static RegistryKey localZoneKey;

	private static ReadOnlyCollection<TimeZoneInfo> systemTimeZones;

	public TimeSpan BaseUtcOffset => default;

	public string DisplayName => null;

	public string Id => null;

	public static TimeZoneInfo Local => null;

	public string StandardName => null;

	public bool SupportsDaylightSavingTime => false;

	public static TimeZoneInfo Utc => null;

	private static string TimeZoneDirectory => null;

	private static bool IsWindows => false;

	private static RegistryKey TimeZoneKey => null;

	private static RegistryKey LocalZoneKey => null;

	internal static bool UtcOffsetOutOfRange(TimeSpan offset)
	{
		return false;
	}

	private static List<AdjustmentRule> CreateAdjustmentRule(int year, out long[] data, out string[] names, string standardNameCurrentYear, string daylightNameCurrentYear)
	{
		data = null;
		names = null;
		return null;
	}

	private static TimeZoneInfo CreateLocalUnity()
	{
		return null;
	}

	[PreserveSig]
	internal static extern uint EnumDynamicTimeZoneInformation(uint dwIndex, out DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation);

	[PreserveSig]
	internal static extern uint GetDynamicTimeZoneInformation(out DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation);

	[PreserveSig]
	internal static extern uint GetDynamicTimeZoneInformationWin32(out DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation);

	[PreserveSig]
	internal static extern uint GetDynamicTimeZoneInformationEffectiveYears(ref DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation, out uint FirstYear, out uint LastYear);

	[PreserveSig]
	internal static extern bool GetTimeZoneInformationForYear(ushort wYear, ref DYNAMIC_TIME_ZONE_INFORMATION pdtzi, out TIME_ZONE_INFORMATION ptzi);

	internal static AdjustmentRule CreateAdjustmentRuleFromTimeZoneInformation(ref DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, DateTime startDate, DateTime endDate, int defaultBaseUtcOffset)
	{
		return null;
	}

	private static bool TransitionTimeFromTimeZoneInformation(DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, out TransitionTime transitionTime, bool readStartDate)
	{
		transitionTime = default;
		return false;
	}

	internal static TimeZoneInfo TryCreateTimeZone(DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation)
	{
		return null;
	}

	internal static TimeZoneInfo GetLocalTimeZoneInfoWinRTFallback()
	{
		return null;
	}

	internal static string GetLocalTimeZoneKeyNameWin32Fallback()
	{
		return null;
	}

	internal static TimeZoneInfo FindSystemTimeZoneByIdWinRTFallback(string id)
	{
		return null;
	}

	internal static List<TimeZoneInfo> GetSystemTimeZonesWinRTFallback()
	{
		return null;
	}

	[PreserveSig]
	private static extern int readlink(string path, byte[] buffer, int buflen);

	private static string readlink(string path)
	{
		return null;
	}

	private static bool TryGetNameFromPath(string path, out string name)
	{
		name = null;
		return false;
	}

	private static TimeZoneInfo CreateLocal()
	{
		return null;
	}

	private static TimeZoneInfo FindSystemTimeZoneByIdCore(string id)
	{
		return null;
	}

	private static void GetSystemTimeZonesCore(List<TimeZoneInfo> systemTimeZones)
	{
	}

	private static string TrimSpecial(string str)
	{
		return null;
	}

	private static bool TryAddTicks(DateTime date, long ticks, out DateTime result, DateTimeKind kind = DateTimeKind.Unspecified)
	{
		result = default;
		return false;
	}

	public static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone)
	{
		return default;
	}

	private DateTime ConvertTimeFromUtc(DateTime dateTime)
	{
		return default;
	}

	public static DateTime ConvertTimeFromUtc(DateTime dateTime, TimeZoneInfo destinationTimeZone)
	{
		return default;
	}

	internal static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfoOptions flags)
	{
		return default;
	}

	public static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone)
	{
		return default;
	}

	private static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfoOptions flags)
	{
		return default;
	}

	internal static TimeSpan GetDateTimeNowUtcOffsetFromUtc(DateTime time, out bool isAmbiguousLocalDst)
	{
		isAmbiguousLocalDst = default;
		return default;
	}

	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName)
	{
		return null;
	}

	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules)
	{
		return null;
	}

	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime)
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(TimeZoneInfo other)
	{
		return false;
	}

	public static TimeZoneInfo FindSystemTimeZoneById(string id)
	{
		return null;
	}

	private static TimeZoneInfo FindSystemTimeZoneByFileName(string id, string filepath)
	{
		return null;
	}

	private static TimeZoneInfo FromRegistryKey(string id, RegistryKey key)
	{
		return null;
	}

	private static void ParseRegTzi(List<AdjustmentRule> adjustmentRules, int start_year, int end_year, byte[] buffer)
	{
	}

	public AdjustmentRule[] GetAdjustmentRules()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public static ReadOnlyCollection<TimeZoneInfo> GetSystemTimeZones()
	{
		return null;
	}

	public TimeSpan GetUtcOffset(DateTime dateTime)
	{
		return default;
	}

	private TimeSpan GetUtcOffset(DateTime dateTime, out bool isDST, bool forOffset = false)
	{
		isDST = default;
		return default;
	}

	private static TimeSpan GetUtcOffsetHelper(DateTime dateTime, TimeZoneInfo tz, out bool isDST, bool forOffset = false)
	{
		isDST = default;
		return default;
	}

	public bool HasSameRules(TimeZoneInfo other)
	{
		return false;
	}

	public bool IsAmbiguousTime(DateTime dateTime)
	{
		return false;
	}

	private bool IsAmbiguousLocalDstFromUtc(DateTime dateTime)
	{
		return false;
	}

	private bool IsInDST(AdjustmentRule rule, DateTime dateTime)
	{
		return false;
	}

	private bool IsInDSTForYear(AdjustmentRule rule, DateTime dateTime, int year)
	{
		return false;
	}

	public bool IsInvalidTime(DateTime dateTime)
	{
		return false;
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	private static void Validate(string id, TimeSpan baseUtcOffset, AdjustmentRule[] adjustmentRules)
	{
	}

	public override string ToString()
	{
		return null;
	}

	private TimeZoneInfo(SerializationInfo info, StreamingContext context)
	{
	}

	private TimeZoneInfo(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime)
	{
	}

	private AdjustmentRule GetApplicableRule(DateTime dateTime)
	{
		return null;
	}

	private bool TryGetTransitionOffset(DateTime dateTime, out TimeSpan offset, out bool isDst, bool forOffset = false)
	{
		offset = default;
		isDst = default;
		return false;
	}

	private static DateTime TransitionPoint(TransitionTime transition, int year)
	{
		return default;
	}

	private static AdjustmentRule[] ValidateRules(List<AdjustmentRule> adjustmentRules)
	{
		return null;
	}

	private static TimeZoneInfo BuildFromStream(string id, Stream stream)
	{
		return null;
	}

	private static bool ValidTZFile(byte[] buffer, int length)
	{
		return false;
	}

	private static int SwapInt32(int i)
	{
		return 0;
	}

	private static int ReadBigEndianInt32(byte[] buffer, int start)
	{
		return 0;
	}

	private static TimeZoneInfo ParseTZBuffer(string id, byte[] buffer, int length)
	{
		return null;
	}

	private static Dictionary<int, string> ParseAbbreviations(byte[] buffer, int index, int count)
	{
		return null;
	}

	private static Dictionary<int, TimeType> ParseTimesTypes(byte[] buffer, int index, int count, Dictionary<int, string> abbreviations)
	{
		return null;
	}

	private static List<KeyValuePair<DateTime, TimeType>> ParseTransitions(byte[] buffer, int index, int count, Dictionary<int, TimeType> time_types)
	{
		return null;
	}

	private static DateTime DateTimeFromUnixTime(long unix_time)
	{
		return default;
	}

	internal static TimeSpan GetLocalUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags)
	{
		return default;
	}

	internal TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags)
	{
		return default;
	}

	internal static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings, out bool isAmbiguousLocalDst)
	{
		isDaylightSavings = default;
		isAmbiguousLocalDst = default;
		return default;
	}

	internal TimeZoneInfo()
	{
	}
}
