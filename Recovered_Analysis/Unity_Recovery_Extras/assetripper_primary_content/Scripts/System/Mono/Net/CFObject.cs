using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFObject : IDisposable
{
	public IntPtr Handle { get; private set; }

	[PreserveSig]
	public static extern IntPtr dlopen(string path, int mode);

	[PreserveSig]
	private static extern IntPtr dlsym(IntPtr handle, string symbol);

	[PreserveSig]
	public static extern void dlclose(IntPtr handle);

	public static IntPtr GetIndirect(IntPtr handle, string symbol)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetCFObjectHandle(IntPtr handle, string symbol)
	{
		return (IntPtr)0;
	}

	public CFObject(IntPtr handle, bool own)
	{
	}

	~CFObject()
	{
	}

	[PreserveSig]
	internal static extern IntPtr CFRetain(IntPtr handle);

	private void Retain()
	{
	}

	[PreserveSig]
	internal static extern void CFRelease(IntPtr handle);

	private void Release()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}
}
