using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFNumber : CFObject
{
	[PreserveSig]
	private static extern bool CFNumberGetValue(IntPtr handle, IntPtr type, out int value);

	public static int AsInt32(IntPtr handle)
	{
		return 0;
	}
}
