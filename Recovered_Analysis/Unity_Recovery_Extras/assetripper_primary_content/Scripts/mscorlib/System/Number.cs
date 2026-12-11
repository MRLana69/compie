using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace System;

[FriendAccessAllowed]
internal class Number
{
	[FriendAccessAllowed]
	internal unsafe struct NumberBuffer(byte* stackBuffer)
	{
		public static readonly int NumberBufferBytes;

		private unsafe byte* baseAddress = null;

		public unsafe char* digits = null;

		public int precision = 0;

		public int scale = 0;

		public bool sign = false;

		public unsafe byte* PackForNative()
		{
			return null;
		}
	}

	public unsafe static bool NumberBufferToDecimal(byte* number, ref decimal value)
	{
		return false;
	}

	internal unsafe static bool NumberBufferToDouble(byte* number, ref double value)
	{
		return false;
	}

	public static string FormatDecimal(decimal value, string format, NumberFormatInfo info)
	{
		return null;
	}

	public static string FormatDouble(double value, string format, NumberFormatInfo info)
	{
		return null;
	}

	public static string FormatInt32(int value, string format, NumberFormatInfo info)
	{
		return null;
	}

	public static string FormatUInt32(uint value, string format, NumberFormatInfo info)
	{
		return null;
	}

	public static string FormatInt64(long value, string format, NumberFormatInfo info)
	{
		return null;
	}

	public static string FormatUInt64(ulong value, string format, NumberFormatInfo info)
	{
		return null;
	}

	public static string FormatSingle(float value, string format, NumberFormatInfo info)
	{
		return null;
	}

	private static bool HexNumberToInt32(ref NumberBuffer number, ref int value)
	{
		return false;
	}

	private static bool HexNumberToInt64(ref NumberBuffer number, ref long value)
	{
		return false;
	}

	private static bool HexNumberToUInt32(ref NumberBuffer number, ref uint value)
	{
		return false;
	}

	private static bool HexNumberToUInt64(ref NumberBuffer number, ref ulong value)
	{
		return false;
	}

	private static bool IsWhite(char ch)
	{
		return false;
	}

	private static bool NumberToInt32(ref NumberBuffer number, ref int value)
	{
		return false;
	}

	private static bool NumberToInt64(ref NumberBuffer number, ref long value)
	{
		return false;
	}

	private static bool NumberToUInt32(ref NumberBuffer number, ref uint value)
	{
		return false;
	}

	private static bool NumberToUInt64(ref NumberBuffer number, ref ulong value)
	{
		return false;
	}

	private unsafe static char* MatchChars(char* p, string str)
	{
		return null;
	}

	private unsafe static char* MatchChars(char* p, char* str)
	{
		return null;
	}

	internal static decimal ParseDecimal(string value, NumberStyles options, NumberFormatInfo numfmt)
	{
		return 0m;
	}

	internal static double ParseDouble(string value, NumberStyles options, NumberFormatInfo numfmt)
	{
		return 0.0;
	}

	internal static int ParseInt32(string s, NumberStyles style, NumberFormatInfo info)
	{
		return 0;
	}

	internal static long ParseInt64(string value, NumberStyles options, NumberFormatInfo numfmt)
	{
		return 0L;
	}

	private unsafe static bool ParseNumber(ref char* str, NumberStyles options, ref NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal)
	{
		return false;
	}

	internal static float ParseSingle(string value, NumberStyles options, NumberFormatInfo numfmt)
	{
		return 0f;
	}

	internal static uint ParseUInt32(string value, NumberStyles options, NumberFormatInfo numfmt)
	{
		return 0u;
	}

	internal static ulong ParseUInt64(string value, NumberStyles options, NumberFormatInfo numfmt)
	{
		return 0uL;
	}

	private static void StringToNumber(string str, NumberStyles options, ref NumberBuffer number, NumberFormatInfo info, bool parseDecimal)
	{
	}

	private static bool TrailingZeros(string s, int index)
	{
		return false;
	}

	internal static bool TryParseDecimal(string value, NumberStyles options, NumberFormatInfo numfmt, out decimal result)
	{
		result = 0m;
		return false;
	}

	internal static bool TryParseDouble(string value, NumberStyles options, NumberFormatInfo numfmt, out double result)
	{
		result = default;
		return false;
	}

	internal static bool TryParseInt32(string s, NumberStyles style, NumberFormatInfo info, out int result)
	{
		result = default;
		return false;
	}

	internal static bool TryParseInt64(string s, NumberStyles style, NumberFormatInfo info, out long result)
	{
		result = default;
		return false;
	}

	internal static bool TryParseSingle(string value, NumberStyles options, NumberFormatInfo numfmt, out float result)
	{
		result = default;
		return false;
	}

	internal static bool TryParseUInt32(string s, NumberStyles style, NumberFormatInfo info, out uint result)
	{
		result = default;
		return false;
	}

	internal static bool TryParseUInt64(string s, NumberStyles style, NumberFormatInfo info, out ulong result)
	{
		result = default;
		return false;
	}

	internal static bool TryStringToNumber(string str, NumberStyles options, ref NumberBuffer number, NumberFormatInfo numfmt, bool parseDecimal)
	{
		return false;
	}

	[FriendAccessAllowed]
	internal static bool TryStringToNumber(string str, NumberStyles options, ref NumberBuffer number, StringBuilder sb, NumberFormatInfo numfmt, bool parseDecimal)
	{
		return false;
	}
}
