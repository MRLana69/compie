using System.Globalization;
using System.Runtime.Serialization;

namespace System;

[Serializable]
public struct Decimal : IFormattable, IComparable, IConvertible, IDeserializationCallback, IComparable<decimal>, IEquatable<decimal>
{
	private const int SignMask = int.MinValue;

	private const byte DECIMAL_NEG = 128;

	private const byte DECIMAL_ADD = 0;

	private const int ScaleMask = 16711680;

	private const int ScaleShift = 16;

	private const int MaxInt32Scale = 9;

	private static uint[] Powers10;

	public static readonly decimal Zero;

	public static readonly decimal One;

	public static readonly decimal MinusOne;

	public static readonly decimal MaxValue;

	public static readonly decimal MinValue;

	private static readonly decimal NearNegativeZero;

	private static readonly decimal NearPositiveZero;

	private int flags = 0;

	private int hi = 0;

	private int lo = 0;

	private int mid = 0;

	public Decimal(int value)
	{
	}

	public Decimal(uint value)
	{
	}

	public Decimal(long value)
	{
	}

	public Decimal(ulong value)
	{
	}

	public Decimal(float value)
	{
	}

	public Decimal(double value)
	{
	}

	public Decimal(int[] bits)
	{
	}

	private void SetBits(int[] bits)
	{
	}

	public Decimal(int lo, int mid, int hi, bool isNegative, byte scale)
	{
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext ctx)
	{
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	private Decimal(int lo, int mid, int hi, int flags)
	{
	}

	internal static decimal Abs(decimal d)
	{
		return 0m;
	}

	public static decimal Add(decimal d1, decimal d2)
	{
		return 0m;
	}

	private static void FCallAddSub(ref decimal d1, ref decimal d2, byte bSign)
	{
	}

	public static int Compare(decimal d1, decimal d2)
	{
		return 0;
	}

	private static int FCallCompare(ref decimal d1, ref decimal d2)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(decimal value)
	{
		return 0;
	}

	public static decimal Divide(decimal d1, decimal d2)
	{
		return 0m;
	}

	private static void FCallDivide(ref decimal d1, ref decimal d2)
	{
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public bool Equals(decimal value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public static decimal Parse(string s, IFormatProvider provider)
	{
		return 0m;
	}

	public static decimal Parse(string s, NumberStyles style, IFormatProvider provider)
	{
		return 0m;
	}

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out decimal result)
	{
		result = 0m;
		return false;
	}

	public static int[] GetBits(decimal d)
	{
		return null;
	}

	internal static decimal ToDecimal(byte[] buffer)
	{
		return 0m;
	}

	internal static decimal Max(decimal d1, decimal d2)
	{
		return 0m;
	}

	internal static decimal Min(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal Multiply(decimal d1, decimal d2)
	{
		return 0m;
	}

	private static void FCallMultiply(ref decimal d1, ref decimal d2)
	{
	}

	public static decimal Negate(decimal d)
	{
		return 0m;
	}

	public static decimal Round(decimal d, int decimals)
	{
		return 0m;
	}

	private static void FCallRound(ref decimal d, int decimals)
	{
	}

	public static byte ToByte(decimal value)
	{
		return 0;
	}

	public static sbyte ToSByte(decimal value)
	{
		return 0;
	}

	public static short ToInt16(decimal value)
	{
		return 0;
	}

	public static double ToDouble(decimal d)
	{
		return 0.0;
	}

	internal static int FCallToInt32(decimal d)
	{
		return 0;
	}

	public static int ToInt32(decimal d)
	{
		return 0;
	}

	public static long ToInt64(decimal d)
	{
		return 0L;
	}

	public static ushort ToUInt16(decimal value)
	{
		return 0;
	}

	public static uint ToUInt32(decimal d)
	{
		return 0u;
	}

	public static ulong ToUInt64(decimal d)
	{
		return 0uL;
	}

	public static float ToSingle(decimal d)
	{
		return 0f;
	}

	public static decimal Truncate(decimal d)
	{
		return 0m;
	}

	private static void FCallTruncate(ref decimal d)
	{
	}

	public static implicit operator decimal(byte value)
	{
		return 0m;
	}

	public static implicit operator decimal(sbyte value)
	{
		return 0m;
	}

	public static implicit operator decimal(short value)
	{
		return 0m;
	}

	public static implicit operator decimal(ushort value)
	{
		return 0m;
	}

	public static implicit operator decimal(char value)
	{
		return 0m;
	}

	public static implicit operator decimal(int value)
	{
		return 0m;
	}

	public static implicit operator decimal(uint value)
	{
		return 0m;
	}

	public static implicit operator decimal(long value)
	{
		return 0m;
	}

	public static implicit operator decimal(ulong value)
	{
		return 0m;
	}

	public static explicit operator decimal(float value)
	{
		return 0m;
	}

	public static explicit operator decimal(double value)
	{
		return 0m;
	}

	public static explicit operator int(decimal value)
	{
		return 0;
	}

	public static explicit operator long(decimal value)
	{
		return 0L;
	}

	public static explicit operator ulong(decimal value)
	{
		return 0uL;
	}

	public static explicit operator float(decimal value)
	{
		return 0f;
	}

	public static explicit operator double(decimal value)
	{
		return 0.0;
	}

	public static decimal operator -(decimal d)
	{
		return 0m;
	}

	public static decimal operator ++(decimal d)
	{
		return 0m;
	}

	public static decimal operator +(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal operator -(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal operator *(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal operator /(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static bool operator ==(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator !=(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator <(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator <=(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator >(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator >=(decimal d1, decimal d2)
	{
		return false;
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}

	bool IConvertible.ToBoolean(IFormatProvider provider)
	{
		return false;
	}

	char IConvertible.ToChar(IFormatProvider provider)
	{
		return '\0';
	}

	sbyte IConvertible.ToSByte(IFormatProvider provider)
	{
		return 0;
	}

	byte IConvertible.ToByte(IFormatProvider provider)
	{
		return 0;
	}

	short IConvertible.ToInt16(IFormatProvider provider)
	{
		return 0;
	}

	ushort IConvertible.ToUInt16(IFormatProvider provider)
	{
		return 0;
	}

	int IConvertible.ToInt32(IFormatProvider provider)
	{
		return 0;
	}

	uint IConvertible.ToUInt32(IFormatProvider provider)
	{
		return 0u;
	}

	long IConvertible.ToInt64(IFormatProvider provider)
	{
		return 0L;
	}

	ulong IConvertible.ToUInt64(IFormatProvider provider)
	{
		return 0uL;
	}

	float IConvertible.ToSingle(IFormatProvider provider)
	{
		return 0f;
	}

	double IConvertible.ToDouble(IFormatProvider provider)
	{
		return 0.0;
	}

	decimal IConvertible.ToDecimal(IFormatProvider provider)
	{
		return 0m;
	}

	DateTime IConvertible.ToDateTime(IFormatProvider provider)
	{
		return default;
	}

	object IConvertible.ToType(Type type, IFormatProvider provider)
	{
		return null;
	}
}
