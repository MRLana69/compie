namespace Utf8Json.Internal;

public static class NumberConverter
{
	public static bool IsNumber(byte c)
	{
		return false;
	}

	public static bool IsNumberRepresentation(byte c)
	{
		return false;
	}

	public static sbyte ReadSByte(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0;
	}

	public static short ReadInt16(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0;
	}

	public static int ReadInt32(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0;
	}

	public static long ReadInt64(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0L;
	}

	public static byte ReadByte(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0;
	}

	public static ushort ReadUInt16(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0;
	}

	public static uint ReadUInt32(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0u;
	}

	public static ulong ReadUInt64(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0uL;
	}

	public static float ReadSingle(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0f;
	}

	public static double ReadDouble(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return 0.0;
	}

	public static int WriteUInt64(ref byte[] buffer, int offset, ulong value)
	{
		return 0;
	}

	public static int WriteInt64(ref byte[] buffer, int offset, long value)
	{
		return 0;
	}

	public static bool ReadBoolean(byte[] bytes, int offset, out int readCount)
	{
		readCount = default;
		return false;
	}
}
