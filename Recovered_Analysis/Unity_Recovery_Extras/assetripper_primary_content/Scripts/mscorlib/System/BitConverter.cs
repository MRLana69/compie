namespace System;

public static class BitConverter
{
	public static readonly bool IsLittleEndian;

	private static bool AmILittleEndian()
	{
		return false;
	}

	public static byte[] GetBytes(bool value)
	{
		return null;
	}

	public static byte[] GetBytes(char value)
	{
		return null;
	}

	public static byte[] GetBytes(short value)
	{
		return null;
	}

	public static byte[] GetBytes(int value)
	{
		return null;
	}

	public static byte[] GetBytes(long value)
	{
		return null;
	}

	public static byte[] GetBytes(ushort value)
	{
		return null;
	}

	public static byte[] GetBytes(uint value)
	{
		return null;
	}

	public static byte[] GetBytes(ulong value)
	{
		return null;
	}

	public static byte[] GetBytes(float value)
	{
		return null;
	}

	public static byte[] GetBytes(double value)
	{
		return null;
	}

	public static short ToInt16(byte[] value, int startIndex)
	{
		return 0;
	}

	public static int ToInt32(byte[] value, int startIndex)
	{
		return 0;
	}

	public static long ToInt64(byte[] value, int startIndex)
	{
		return 0L;
	}

	public static ushort ToUInt16(byte[] value, int startIndex)
	{
		return 0;
	}

	public static uint ToUInt32(byte[] value, int startIndex)
	{
		return 0u;
	}

	public static ulong ToUInt64(byte[] value, int startIndex)
	{
		return 0uL;
	}

	private static char GetHexValue(int i)
	{
		return '\0';
	}

	public static string ToString(byte[] value, int startIndex, int length)
	{
		return null;
	}

	public static string ToString(byte[] value)
	{
		return null;
	}

	public static long DoubleToInt64Bits(double value)
	{
		return 0L;
	}

	public static double Int64BitsToDouble(long value)
	{
		return 0.0;
	}
}
