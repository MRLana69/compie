using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFArray : CFObject
{
	private static readonly IntPtr kCFTypeArrayCallbacks;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public IntPtr get_Item(int index)
	{
		return (IntPtr)0;
	}

	public CFArray(IntPtr handle, bool own)
		: base((IntPtr)0, own: false)
	{
	}

	static CFArray()
	{
	}

	[PreserveSig]
	private static extern IntPtr CFArrayGetCount(IntPtr handle);

	[PreserveSig]
	private static extern IntPtr CFArrayGetValueAtIndex(IntPtr handle, IntPtr index);
}
