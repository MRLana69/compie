using System.Collections.Generic;

namespace UnityEngine.Rendering;

public abstract class RenderPipeline
{
	public bool disposed { get; private set; }

	protected abstract void Render(ScriptableRenderContext context, Camera[] cameras);

	protected virtual void ProcessRenderRequests(ScriptableRenderContext context, Camera camera, List<Camera.RenderRequest> renderRequests)
	{
	}

	internal void InternalRender(ScriptableRenderContext context, Camera[] cameras)
	{
	}

	internal void InternalRenderWithRequests(ScriptableRenderContext context, Camera[] cameras, List<Camera.RenderRequest> renderRequests)
	{
	}

	internal void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}
}
