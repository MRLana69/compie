using System;

namespace Utf8Json.Internal.DoubleConversion;

internal static class StringToDoubleConverter
{
	[ThreadStatic]
	private static byte[] kBuffer;

	[ThreadStatic]
	private static byte[] fallbackBuffer;

	private static readonly byte[] infinity_symbol_;

	private static readonly byte[] nan_symbol_;

	private static readonly byte[] kWhitespaceTable7;

	private static readonly int kWhitespaceTable7Length;

	private static readonly ushort[] kWhitespaceTable16;

	private static readonly int kWhitespaceTable16Length;

	private static byte[] GetBuffer()
	{
		return null;
	}

	private static byte[] GetFallbackBuffer()
	{
		return null;
	}

	public static double ToDouble(byte[] buffer, int offset, out int readCount)
	{
		readCount = default;
		return 0.0;
	}

	public static float ToSingle(byte[] buffer, int offset, out int readCount)
	{
		readCount = default;
		return 0f;
	}

	private static bool isWhitespace(int x)
	{
		return false;
	}

	private static bool AdvanceToNonspace(ref Iterator current, Iterator end)
	{
		return false;
	}

	private static bool ConsumeSubString(ref Iterator current, Iterator end, byte[] substring)
	{
		return false;
	}

	private static bool ConsumeFirstCharacter(ref Iterator iter, byte[] str, int offset)
	{
		return false;
	}

	private static double SignedZero(bool sign)
	{
		return 0.0;
	}

	private static double StringToIeee(Iterator input, int length, bool read_as_double, out int processed_characters_count)
	{
		processed_characters_count = default;
		return 0.0;
	}
}
