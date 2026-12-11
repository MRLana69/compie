using Microsoft.Win32.SafeHandles;

namespace System.Runtime.InteropServices;

public abstract class SafeBuffer : SafeHandleZeroOrMinusOneIsInvalid
{
	private bool inited;

	public unsafe void AcquirePointer(ref byte* pointer)
	{
	}

	public void ReleasePointer()
	{
	}
}
