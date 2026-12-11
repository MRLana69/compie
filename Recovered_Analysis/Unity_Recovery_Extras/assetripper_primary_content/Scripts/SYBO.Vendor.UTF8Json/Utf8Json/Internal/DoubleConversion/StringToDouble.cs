using System;

namespace Utf8Json.Internal.DoubleConversion;

internal static class StringToDouble
{
	[ThreadStatic]
	private static byte[] copyBuffer;

	private static readonly double[] exact_powers_of_ten;

	private static readonly int kExactPowersOfTenSize;

	private static byte[] GetCopyBuffer()
	{
		return null;
	}

	private static Vector TrimLeadingZeros(Vector buffer)
	{
		return default;
	}

	private static Vector TrimTrailingZeros(Vector buffer)
	{
		return default;
	}

	private static void CutToMaxSignificantDigits(Vector buffer, int exponent, byte[] significant_buffer, out int significant_exponent)
	{
		significant_exponent = default;
	}

	private static void TrimAndCut(Vector buffer, int exponent, byte[] buffer_copy_space, int space_size, out Vector trimmed, out int updated_exponent)
	{
		trimmed = default;
		updated_exponent = default;
	}

	private static ulong ReadUint64(Vector buffer, out int number_of_read_digits)
	{
		number_of_read_digits = default;
		return 0uL;
	}

	private static void ReadDiyFp(Vector buffer, out DiyFp result, out int remaining_decimals)
	{
		result = default;
		remaining_decimals = default;
	}

	private static bool DoubleStrtod(Vector trimmed, int exponent, out double result)
	{
		result = default;
		return false;
	}

	private static DiyFp AdjustmentPowerOfTen(int exponent)
	{
		return default;
	}

	private static bool DiyFpStrtod(Vector buffer, int exponent, out double result)
	{
		result = default;
		return false;
	}

	private static bool ComputeGuess(Vector trimmed, int exponent, out double guess)
	{
		guess = default;
		return false;
	}

	public static double? Strtod(Vector buffer, int exponent)
	{
		return null;
	}

	public static float? Strtof(Vector buffer, int exponent)
	{
		return null;
	}
}
