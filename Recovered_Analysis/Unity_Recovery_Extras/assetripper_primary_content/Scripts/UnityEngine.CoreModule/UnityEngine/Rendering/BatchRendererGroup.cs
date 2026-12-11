using System;
using System.Runtime.InteropServices;
using Unity.Jobs;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class BatchRendererGroup
{
	public delegate JobHandle OnPerformCulling(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext);

	private IntPtr m_GroupHandle;

	private OnPerformCulling m_PerformCulling;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters)
	{
	}
}
