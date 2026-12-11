namespace System;

public static class Buffer
{
	internal static bool InternalBlockCopy(Array src, int srcOffsetBytes, Array dst, int dstOffsetBytes, int byteCount)
	{
		return false;
	}

	internal unsafe static int IndexOfByte(byte* src, byte value, int index, int count)
	{
		return 0;
	}

	private static int _ByteLength(Array array)
	{
		return 0;
	}

	internal unsafe static void ZeroMemory(byte* src, long len)
	{
	}

	internal unsafe static void Memcpy(byte[] dest, int destIndex, byte* src, int srcIndex, int len)
	{
	}

	internal unsafe static void Memcpy(byte* pDest, int destIndex, byte[] src, int srcIndex, int len)
	{
	}

	public static int ByteLength(Array array)
	{
		return 0;
	}

	public static void BlockCopy(Array src, int srcOffset, Array dst, int dstOffset, int count)
	{
	}

	internal unsafe static void memcpy4(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void memcpy2(byte* dest, byte* src, int size)
	{
	}

	private unsafe static void memcpy1(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void Memcpy(byte* dest, byte* src, int size)
	{
	}
}
