using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;

namespace Unity.Jobs;

[UnityEngine.Bindings.NativeType]
public struct JobHandle
{
	[NativeDisableUnsafePtrRestriction]
	internal IntPtr jobGroup;

	internal int version;

	[UnityEngine.Bindings.NativeMethod]
	public static void ScheduleBatchedJobs()
	{
	}
}
