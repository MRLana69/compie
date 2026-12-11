using System.Globalization;
using System.Text;

namespace System.Numerics;

internal static class BigNumber
{
	private struct BigNumberBuffer
	{
		public StringBuilder digits;

		public int precision;

		public int scale;

		public bool sign;

		public static BigNumberBuffer Create()
		{
			return default;
		}
	}

	internal static bool TryValidateParseStyleInteger(NumberStyles style, out ArgumentException e)
	{
		e = null;
		return false;
	}

	internal static bool TryParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info, out BigInteger result)
	{
		result = default;
		return false;
	}

	internal static BigInteger ParseBigInteger(string value, NumberStyles style, NumberFormatInfo info)
	{
		return default;
	}

	private static ReadOnlySpan<char> AsReadOnlySpan(string s)
	{
		return default;
	}

	internal static BigInteger ParseBigInteger(ReadOnlySpan<char> value, NumberStyles style, NumberFormatInfo info)
	{
		return default;
	}

	private static bool HexNumberToBigInteger(ref BigNumberBuffer number, ref BigInteger value)
	{
		return false;
	}

	private static bool NumberToBigInteger(ref BigNumberBuffer number, ref BigInteger value)
	{
		return false;
	}

	internal static char ParseFormatSpecifier(string format, out int digits)
	{
		digits = default;
		return '\0';
	}

	private static string FormatBigIntegerToHexString(BigInteger value, char format, int digits, NumberFormatInfo info)
	{
		return null;
	}

	internal static string FormatBigInteger(BigInteger value, string format, NumberFormatInfo info)
	{
		return null;
	}
}
