using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFUrl : CFObject
{
	public CFUrl(IntPtr handle, bool own)
		: base((IntPtr)0, own: false)
	{
	}

	[PreserveSig]
	private static extern IntPtr CFURLCreateWithString(IntPtr allocator, IntPtr str, IntPtr baseURL);

	public static CFUrl Create(string absolute)
	{
		return null;
	}
}
