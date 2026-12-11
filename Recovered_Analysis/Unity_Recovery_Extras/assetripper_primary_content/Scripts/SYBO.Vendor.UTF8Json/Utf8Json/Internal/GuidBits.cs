using System;
using System.Runtime.InteropServices;

namespace Utf8Json.Internal;

[StructLayout((LayoutKind)2, Pack = 1, Size = 16)]
internal struct GuidBits
{
	[FieldOffset(0)]
	public readonly Guid Value = default;

	[FieldOffset(0)]
	public readonly byte Byte0 = 0;

	[FieldOffset(1)]
	public readonly byte Byte1 = 0;

	[FieldOffset(2)]
	public readonly byte Byte2 = 0;

	[FieldOffset(3)]
	public readonly byte Byte3 = 0;

	[FieldOffset(4)]
	public readonly byte Byte4 = 0;

	[FieldOffset(5)]
	public readonly byte Byte5 = 0;

	[FieldOffset(6)]
	public readonly byte Byte6 = 0;

	[FieldOffset(7)]
	public readonly byte Byte7 = 0;

	[FieldOffset(8)]
	public readonly byte Byte8 = 0;

	[FieldOffset(9)]
	public readonly byte Byte9 = 0;

	[FieldOffset(10)]
	public readonly byte Byte10 = 0;

	[FieldOffset(11)]
	public readonly byte Byte11 = 0;

	[FieldOffset(12)]
	public readonly byte Byte12 = 0;

	[FieldOffset(13)]
	public readonly byte Byte13 = 0;

	[FieldOffset(14)]
	public readonly byte Byte14 = 0;

	[FieldOffset(15)]
	public readonly byte Byte15 = 0;

	private static byte[] byteToHexStringHigh;

	private static byte[] byteToHexStringLow;

	public GuidBits(ref Guid value)
	{
	}

	public GuidBits(ref ArraySegment<byte> utf8string)
	{
	}

	private static byte Parse(byte[] bytes, int highOffset)
	{
		return 0;
	}

	private static byte SwitchParse(byte b)
	{
		return 0;
	}

	public void Write(byte[] buffer, int offset)
	{
	}
}
