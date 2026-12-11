using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

public static class RenderPipelineManager
{
	internal static RenderPipelineAsset s_CurrentPipelineAsset;

	private static Camera[] s_Cameras;

	private static int s_CameraCapacity;

	public static RenderPipeline currentPipeline { get; private set; }

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void CleanupRenderPipeline()
	{
	}

	private static void GetCameras(ScriptableRenderContext context)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr, List<Camera.RenderRequest> renderRequests)
	{
	}

	internal static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset)
	{
	}
}
