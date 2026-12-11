using System;

namespace Mono;

internal struct SafeGPtrArrayHandle : IDisposable
{
	private RuntimeGPtrArrayHandle handle = default;

	internal int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	internal IntPtr get_Item(int i)
	{
		return (IntPtr)0;
	}

	internal SafeGPtrArrayHandle(IntPtr ptr)
	{
	}

	public void Dispose()
	{
	}
}
