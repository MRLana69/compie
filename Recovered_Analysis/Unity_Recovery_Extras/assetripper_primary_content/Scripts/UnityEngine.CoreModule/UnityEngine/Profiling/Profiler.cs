using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class Profiler
{
	[UnityEngine.Bindings.NativeMethod]
	public static long GetMonoUsedSizeLong()
	{
		return 0L;
	}

	[UnityEngine.Bindings.NativeMethod]
	public static long GetTotalAllocatedMemoryLong()
	{
		return 0L;
	}

	[UnityEngine.Bindings.NativeMethod]
	public static long GetTotalReservedMemoryLong()
	{
		return 0L;
	}
}
