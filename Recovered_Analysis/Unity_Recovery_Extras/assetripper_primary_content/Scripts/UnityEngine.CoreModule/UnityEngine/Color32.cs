using System;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)2)]
[UnityEngine.Scripting.UsedByNativeCode]
public struct Color32(byte r, byte g, byte b, byte a) : IFormattable
{
	[FieldOffset(0)]
	[UnityEngine.Bindings.Ignore]
	private int rgba = 0;

	[FieldOffset(0)]
	public byte r = 0;

	[FieldOffset(1)]
	public byte g = 0;

	[FieldOffset(2)]
	public byte b = 0;

	[FieldOffset(3)]
	public byte a = 0;

	public static implicit operator Color32(Color c)
	{
		return default;
	}

	public static implicit operator Color(Color32 c)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}
}
