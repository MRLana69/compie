using System;

namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeFindHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal SafeFindHandle(IntPtr preexistingHandle)
		: base(ownsHandle: false)
	{
	}

	protected override bool ReleaseHandle()
	{
		return false;
	}
}
