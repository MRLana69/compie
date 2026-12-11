using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UnityEngine.Scripting.RequiredByNativeCode]
public class OnDemandRendering
{
	private static int m_RenderFrameInterval;

	public static int renderFrameInterval => 0;

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void GetRenderFrameInterval(out int frameInterval)
	{
		frameInterval = default;
	}
}
