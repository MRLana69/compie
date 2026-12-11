using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFDictionary : CFObject
{
	private static readonly IntPtr KeyCallbacks;

	private static readonly IntPtr ValueCallbacks;

	// C# has no syntax for parameterized property 'Item'.
	public IntPtr get_Item(IntPtr key)
	{
		return (IntPtr)0;
	}

	static CFDictionary()
	{
	}

	public CFDictionary(IntPtr handle, bool own)
		: base((IntPtr)0, own: false)
	{
	}

	[PreserveSig]
	private static extern IntPtr CFDictionaryGetValue(IntPtr handle, IntPtr key);

	public IntPtr GetValue(IntPtr key)
	{
		return (IntPtr)0;
	}
}
