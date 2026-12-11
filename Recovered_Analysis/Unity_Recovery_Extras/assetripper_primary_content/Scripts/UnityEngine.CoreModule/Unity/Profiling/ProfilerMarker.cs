using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Scripting;

namespace Unity.Profiling;

[UnityEngine.Scripting.UsedByNativeCode]
public struct ProfilerMarker(string name)
{
	[NonSerialized]
	[NativeDisableUnsafePtrRestriction]
	internal readonly IntPtr m_Ptr = (IntPtr)0;
}
