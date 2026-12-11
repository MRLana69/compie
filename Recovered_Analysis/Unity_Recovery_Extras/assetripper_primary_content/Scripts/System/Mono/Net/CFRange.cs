using System;

namespace Mono.Net;

internal struct CFRange(int loc, int len)
{
	public IntPtr Location = (IntPtr)0;

	public IntPtr Length = (IntPtr)0;
}
