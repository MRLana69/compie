using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
[StructLayout((LayoutKind)3)]
public struct DateTimeOffset : IComparable, IFormattable, ISerializable, IDeserializationCallback, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset>
{
	public static readonly DateTimeOffset MinValue;

	public static readonly DateTimeOffset MaxValue;

	private DateTime m_dateTime = default;

	private short m_offsetMinutes = 0;

	public static DateTimeOffset Now => default;

	public DateTime DateTime => default;

	public DateTime UtcDateTime => default;

	public DateTime LocalDateTime => default;

	private DateTime ClockDateTime => default;

	public int Day => 0;

	public int Hour => 0;

	public int Minute => 0;

	public int Month => 0;

	public TimeSpan Offset => default;

	public int Second => 0;

	public long Ticks => 0L;

	public int Year => 0;

	public DateTimeOffset(long ticks, TimeSpan offset)
	{
	}

	public DateTimeOffset(DateTime dateTime)
	{
	}

	public DateTimeOffset(DateTime dateTime, TimeSpan offset)
	{
	}

	public DateTimeOffset(int year, int month, int day, int hour, int minute, int second, TimeSpan offset)
	{
	}

	public DateTimeOffset AddTicks(long ticks)
	{
		return default;
	}

	public static int Compare(DateTimeOffset first, DateTimeOffset second)
	{
		return 0;
	}

	int IComparable.CompareTo(object obj)
	{
		return 0;
	}

	public int CompareTo(DateTimeOffset other)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(DateTimeOffset other)
	{
		return false;
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	private DateTimeOffset(SerializationInfo info, StreamingContext context)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider)
	{
		return default;
	}

	public static DateTimeOffset Parse(string input, IFormatProvider formatProvider, DateTimeStyles styles)
	{
		return default;
	}

	public long ToUnixTimeMilliseconds()
	{
		return 0L;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	public static bool TryParse(string input, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result)
	{
		result = default;
		return false;
	}

	public static bool TryParseExact(string input, string format, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result)
	{
		result = default;
		return false;
	}

	public static bool TryParseExact(string input, string[] formats, IFormatProvider formatProvider, DateTimeStyles styles, out DateTimeOffset result)
	{
		result = default;
		return false;
	}

	private static short ValidateOffset(TimeSpan offset)
	{
		return 0;
	}

	private static DateTime ValidateDate(DateTime dateTime, TimeSpan offset)
	{
		return default;
	}

	private static DateTimeStyles ValidateStyles(DateTimeStyles style, string parameterName)
	{
		return DateTimeStyles.None;
	}

	public static implicit operator DateTimeOffset(DateTime dateTime)
	{
		return default;
	}

	public static bool operator ==(DateTimeOffset left, DateTimeOffset right)
	{
		return false;
	}

	public static bool operator !=(DateTimeOffset left, DateTimeOffset right)
	{
		return false;
	}
}
