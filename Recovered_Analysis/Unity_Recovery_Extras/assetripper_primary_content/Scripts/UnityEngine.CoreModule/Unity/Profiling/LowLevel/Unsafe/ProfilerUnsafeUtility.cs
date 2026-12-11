using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.Profiling.LowLevel.Unsafe;

[UnityEngine.Scripting.UsedByNativeCode]
public static class ProfilerUnsafeUtility
{
	[UnityEngine.Bindings.ThreadSafe]
	public static IntPtr CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount)
	{
		return (IntPtr)0;
	}
}
