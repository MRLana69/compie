using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace System;

internal sealed class NumberFormatter
{
	private class CustomInfo
	{
		public bool UseGroup;

		public int DecimalDigits;

		public int DecimalPointPos;

		public int DecimalTailSharpDigits;

		public int IntegerDigits;

		public int IntegerHeadSharpDigits;

		public int IntegerHeadPos;

		public bool UseExponent;

		public int ExponentDigits;

		public int ExponentTailSharpDigits;

		public bool ExponentNegativeSignOnly;

		public int DividePlaces;

		public int Percents;

		public int Permilles;

		public static void GetActiveSection(string format, ref bool positive, bool zero, ref int offset, ref int length)
		{
		}

		public static CustomInfo Parse(string format, int offset, int length, NumberFormatInfo nfi)
		{
			return null;
		}

		public string Format(string format, int offset, int length, NumberFormatInfo nfi, bool positive, StringBuilder sb_int, StringBuilder sb_dec, StringBuilder sb_exp)
		{
			return null;
		}
	}

	private unsafe static readonly ulong* MantissaBitsTable;

	private unsafe static readonly int* TensExponentTable;

	private unsafe static readonly char* DigitLowerTable;

	private unsafe static readonly char* DigitUpperTable;

	private unsafe static readonly long* TenPowersList;

	private unsafe static readonly int* DecHexDigits;

	private NumberFormatInfo _nfi;

	private char[] _cbuf;

	private bool _NaN;

	private bool _infinity;

	private bool _isCustomFormat;

	private bool _specifierIsUpper;

	private bool _positive;

	private char _specifier;

	private int _precision;

	private int _defPrecision;

	private int _digitsLen;

	private int _offset;

	private int _decPointPos;

	private uint _val1;

	private uint _val2;

	private uint _val3;

	private uint _val4;

	private int _ind;

	[ThreadStatic]
	private static NumberFormatter threadNumberFormatter;

	[ThreadStatic]
	private static NumberFormatter userFormatProvider;

	private CultureInfo CurrentCulture
	{
		set
		{
		}
	}

	private int IntegerDigits => 0;

	private int DecimalDigits => 0;

	private bool IsFloatingSource => false;

	private bool IsZero => false;

	private bool IsZeroInteger => false;

	private unsafe static void GetFormatterTables(out ulong* MantissaBitsTable, out int* TensExponentTable, out char* DigitLowerTable, out char* DigitUpperTable, out long* TenPowersList, out int* DecHexDigits)
	{
		Unsafe.As<ulong*, @null>(ref MantissaBitsTable) = null;
		Unsafe.As<int*, @null>(ref TensExponentTable) = null;
		Unsafe.As<char*, @null>(ref DigitLowerTable) = null;
		Unsafe.As<char*, @null>(ref DigitUpperTable) = null;
		Unsafe.As<long*, @null>(ref TenPowersList) = null;
		Unsafe.As<int*, @null>(ref DecHexDigits) = null;
	}

	static NumberFormatter()
	{
	}

	private static long GetTenPowerOf(int i)
	{
		return 0L;
	}

	private void InitDecHexDigits(uint value)
	{
	}

	private void InitDecHexDigits(ulong value)
	{
	}

	private void InitDecHexDigits(uint hi, ulong lo)
	{
	}

	private static uint FastToDecHex(int val)
	{
		return 0u;
	}

	private static uint ToDecHex(int val)
	{
		return 0u;
	}

	private static int FastDecHexLen(int val)
	{
		return 0;
	}

	private static int DecHexLen(uint val)
	{
		return 0;
	}

	private int DecHexLen()
	{
		return 0;
	}

	private static int ScaleOrder(long hi)
	{
		return 0;
	}

	private int InitialFloatingPrecision()
	{
		return 0;
	}

	private static int ParsePrecision(string format)
	{
		return 0;
	}

	private NumberFormatter(Thread current)
	{
	}

	private void Init(string format)
	{
	}

	private void InitHex(ulong value)
	{
	}

	private void Init(string format, int value, int defPrecision)
	{
	}

	private void Init(string format, uint value, int defPrecision)
	{
	}

	private void Init(string format, long value)
	{
	}

	private void Init(string format, ulong value)
	{
	}

	private void Init(string format, double value, int defPrecision)
	{
	}

	private void Init(string format, decimal value)
	{
	}

	private void ResetCharBuf(int size)
	{
	}

	private void Resize(int len)
	{
	}

	private void Append(char c)
	{
	}

	private void Append(char c, int cnt)
	{
	}

	private void Append(string s)
	{
	}

	private NumberFormatInfo GetNumberFormatInstance(IFormatProvider fp)
	{
		return null;
	}

	private void RoundPos(int pos)
	{
	}

	private bool RoundDecimal(int decimals)
	{
		return false;
	}

	private bool RoundBits(int shift)
	{
		return false;
	}

	private void RemoveTrailingZeros()
	{
	}

	private void AddOneToDecHex()
	{
	}

	private static uint AddOneToDecHex(uint val)
	{
		return 0u;
	}

	private int CountTrailingZeros()
	{
		return 0;
	}

	private static int CountTrailingZeros(uint val)
	{
		return 0;
	}

	private static NumberFormatter GetInstance(IFormatProvider fp)
	{
		return null;
	}

	private void Release()
	{
	}

	public static string NumberToString(string format, uint value, IFormatProvider fp)
	{
		return null;
	}

	public static string NumberToString(string format, int value, IFormatProvider fp)
	{
		return null;
	}

	public static string NumberToString(string format, ulong value, IFormatProvider fp)
	{
		return null;
	}

	public static string NumberToString(string format, long value, IFormatProvider fp)
	{
		return null;
	}

	public static string NumberToString(string format, float value, IFormatProvider fp)
	{
		return null;
	}

	public static string NumberToString(string format, double value, IFormatProvider fp)
	{
		return null;
	}

	public static string NumberToString(string format, decimal value, IFormatProvider fp)
	{
		return null;
	}

	private string IntegerToString(string format, IFormatProvider fp)
	{
		return null;
	}

	private string NumberToString(string format, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatCurrency(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatDecimal(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatHexadecimal(int precision)
	{
		return null;
	}

	private string FormatFixedPoint(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatRoundtrip(double origval, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatRoundtrip(float origval, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatGeneral(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatNumber(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatPercent(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatExponential(int precision, NumberFormatInfo nfi)
	{
		return null;
	}

	private string FormatExponential(int precision, NumberFormatInfo nfi, int expDigits)
	{
		return null;
	}

	private string FormatCustom(string format, NumberFormatInfo nfi)
	{
		return null;
	}

	private static void ZeroTrimEnd(StringBuilder sb, bool canEmpty)
	{
	}

	private static bool IsZeroOnly(StringBuilder sb)
	{
		return false;
	}

	private static void AppendNonNegativeNumber(StringBuilder sb, int v)
	{
	}

	private void AppendIntegerString(int minLength, StringBuilder sb)
	{
	}

	private void AppendIntegerString(int minLength)
	{
	}

	private void AppendDecimalString(int precision, StringBuilder sb)
	{
	}

	private void AppendDecimalString(int precision)
	{
	}

	private void AppendIntegerStringWithGroupSeparator(int[] groups, string groupSeparator)
	{
	}

	private void AppendExponent(NumberFormatInfo nfi, int exponent, int minDigits)
	{
	}

	private void AppendOneDigit(int start)
	{
	}

	private void AppendDigits(int start, int end)
	{
	}

	private void AppendDigits(int start, int end, StringBuilder sb)
	{
	}

	private void Multiply10(int count)
	{
	}

	private void Divide10(int count)
	{
	}

	private NumberFormatter GetClone()
	{
		return null;
	}
}
