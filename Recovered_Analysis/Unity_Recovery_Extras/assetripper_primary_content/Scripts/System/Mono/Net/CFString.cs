using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFString : CFObject
{
	private string str;

	public CFString(IntPtr handle, bool own)
		: base((IntPtr)0, own: false)
	{
	}

	[PreserveSig]
	private static extern IntPtr CFStringCreateWithCharacters(IntPtr alloc, IntPtr chars, IntPtr length);

	public static CFString Create(string value)
	{
		return null;
	}

	[PreserveSig]
	private static extern IntPtr CFStringGetLength(IntPtr handle);

	[PreserveSig]
	private static extern IntPtr CFStringGetCharactersPtr(IntPtr handle);

	[PreserveSig]
	private static extern IntPtr CFStringGetCharacters(IntPtr handle, CFRange range, IntPtr buffer);

	public static string AsString(IntPtr handle)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
