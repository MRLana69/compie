using System;
using System.Runtime.InteropServices;

namespace Mono.Net;

internal class CFRunLoop : CFObject
{
	public static CFRunLoop CurrentRunLoop => null;

	[PreserveSig]
	private static extern void CFRunLoopAddSource(IntPtr rl, IntPtr source, IntPtr mode);

	[PreserveSig]
	private static extern void CFRunLoopRemoveSource(IntPtr rl, IntPtr source, IntPtr mode);

	[PreserveSig]
	private static extern int CFRunLoopRunInMode(IntPtr mode, double seconds, bool returnAfterSourceHandled);

	[PreserveSig]
	private static extern IntPtr CFRunLoopGetCurrent();

	[PreserveSig]
	private static extern void CFRunLoopStop(IntPtr rl);

	public CFRunLoop(IntPtr handle, bool own)
		: base((IntPtr)0, own: false)
	{
	}

	public void AddSource(IntPtr source, CFString mode)
	{
	}

	public void RemoveSource(IntPtr source, CFString mode)
	{
	}

	public int RunInMode(CFString mode, double seconds, bool returnAfterSourceHandled)
	{
		return 0;
	}

	public void Stop()
	{
	}
}
