using System;

namespace Mono;

internal struct RuntimeGPtrArrayHandle
{
	private unsafe RuntimeStructs.GPtrArray* value = null;

	internal int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	internal IntPtr get_Item(int i)
	{
		return (IntPtr)0;
	}

	internal unsafe RuntimeGPtrArrayHandle(IntPtr ptr)
	{
	}

	internal IntPtr Lookup(int i)
	{
		return (IntPtr)0;
	}

	private unsafe static void GPtrArrayFree(RuntimeStructs.GPtrArray* value)
	{
	}

	internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h)
	{
	}
}
