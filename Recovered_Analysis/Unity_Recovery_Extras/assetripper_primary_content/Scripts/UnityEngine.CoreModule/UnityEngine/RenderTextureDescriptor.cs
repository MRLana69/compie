using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine;

public struct RenderTextureDescriptor
{
	private GraphicsFormat _graphicsFormat = GraphicsFormat.None;

	private GraphicsFormat stencilFormat = GraphicsFormat.None;

	private int _depthBufferBits = 0;

	private static int[] depthFormatBits;

	private RenderTextureCreationFlags _flags = (RenderTextureCreationFlags)0;

	public int width { get; set; } = 0;

	public int height { get; set; } = 0;

	public int msaaSamples { get; set; } = 0;

	public int volumeDepth { get; set; } = 0;

	public int mipCount { set; }

	public GraphicsFormat graphicsFormat
	{
		get
		{
			return GraphicsFormat.None;
		}
		set
		{
		}
	}

	public int depthBufferBits
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public TextureDimension dimension { set; }

	public ShadowSamplingMode shadowSamplingMode { set; }

	public VRTextureUsage vrUsage { set; }

	public RenderTextureMemoryless memoryless { set; }

	internal bool createdFromScript
	{
		set
		{
		}
	}

	public bool useDynamicScale
	{
		set
		{
		}
	}

	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits)
	{
	}

	public RenderTextureDescriptor(int width, int height, GraphicsFormat colorFormat, int depthBufferBits, int mipCount)
	{
	}

	private void SetOrClearRenderTextureCreationFlag(bool value, RenderTextureCreationFlags flag)
	{
	}
}
