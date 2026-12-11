using System.Runtime.InteropServices;

namespace System;

[StructLayout((LayoutKind)0)]
internal sealed class Pinnable<T>
{
	public T Data;
}
