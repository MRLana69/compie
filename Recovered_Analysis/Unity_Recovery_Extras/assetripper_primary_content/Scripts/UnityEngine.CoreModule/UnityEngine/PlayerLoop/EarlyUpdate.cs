using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.PlayerLoop;

[StructLayout((LayoutKind)0, Size = 1)]
[UnityEngine.Scripting.RequiredByNativeCode]
public struct EarlyUpdate
{
	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct PollPlayerConnection
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ProfilerStartFrame
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct PollHtcsPlayerConnection
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct GpuTimestamp
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct AnalyticsCoreStatsUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UnityWebRequestUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateStreamingManager
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ExecuteMainThreadJobs
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ProcessMouseInWindow
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ClearIntermediateRenderers
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ClearLines
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct PresentBeforeUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ResetFrameStatsAfterPresent
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateAsyncReadbackManager
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateTextureStreamingManager
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdatePreloading
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct RendererNotifyInvisible
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct PlayerCleanupCachedData
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateMainGameViewRect
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateCanvasRectTransform
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateInputManager
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ProcessRemoteInput
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct XRUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ScriptRunDelayedStartupFrame
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct UpdateKinect
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct DeliverIosPlatformEvents
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct DispatchEventQueueEvents
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct PhysicsResetInterpolatedTransformPosition
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct SpriteAtlasManagerUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[Obsolete]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct TangoUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct ARCoreUpdate
	{
	}

	[StructLayout((LayoutKind)0, Size = 1)]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public struct PerformanceAnalyticsUpdate
	{
	}
}
