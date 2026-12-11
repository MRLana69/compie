using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class RenderTexture : Texture
{
	public override int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public GraphicsFormat graphicsFormat
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool useMipMap
	{
		set
		{
		}
	}

	public bool autoGenerateMips
	{
		set
		{
		}
	}

	public int antiAliasing
	{
		set
		{
		}
	}

	public static RenderTexture active
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int depth
	{
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public RenderTextureDescriptor descriptor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.FreeFunction]
	private static RenderTexture GetActive()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void SetActive(RenderTexture rt)
	{
	}

	public void DiscardContents(bool discardColor, bool discardDepth)
	{
	}

	public void DiscardContents()
	{
	}

	public bool Create()
	{
		return false;
	}

	public void Release()
	{
	}

	internal void SetSRGBReadWrite(bool srgb)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Create([UnityEngine.Writable] RenderTexture rt)
	{
	}

	private void SetRenderTextureDescriptor(RenderTextureDescriptor desc)
	{
	}

	private RenderTextureDescriptor GetDescriptor()
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static RenderTexture GetTemporary_Internal(RenderTextureDescriptor desc)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void ReleaseTemporary(RenderTexture temp)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	protected internal RenderTexture()
	{
	}

	public RenderTexture(RenderTextureDescriptor desc)
	{
	}

	public RenderTexture(RenderTexture textureToCopy)
	{
	}

	public RenderTexture(int width, int height, int depth, DefaultFormat format)
	{
	}

	public RenderTexture(int width, int height, int depth, GraphicsFormat format)
	{
	}

	public RenderTexture(int width, int height, int depth, GraphicsFormat format, int mipCount)
	{
	}

	public RenderTexture(int width, int height, int depth, RenderTextureFormat format, RenderTextureReadWrite readWrite)
	{
	}

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format)
	{
	}

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth)
	{
	}

	[ExcludeFromDocs]
	public RenderTexture(int width, int height, int depth, RenderTextureFormat format, int mipCount)
	{
	}

	private static void ValidateRenderTextureDesc(RenderTextureDescriptor desc)
	{
	}

	internal static GraphicsFormat GetCompatibleFormat(RenderTextureFormat renderTextureFormat, RenderTextureReadWrite readWrite)
	{
		return GraphicsFormat.None;
	}

	public static RenderTexture GetTemporary(RenderTextureDescriptor desc)
	{
		return null;
	}

	private static RenderTexture GetTemporaryImpl(int width, int height, int depthBuffer, GraphicsFormat format, int antiAliasing = 1, RenderTextureMemoryless memorylessMode = RenderTextureMemoryless.None, VRTextureUsage vrUsage = VRTextureUsage.None, bool useDynamicScale = false)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format)
	{
		return null;
	}

	private void SetRenderTextureDescriptor_Injected(ref RenderTextureDescriptor desc)
	{
	}

	private void GetDescriptor_Injected(out RenderTextureDescriptor ret)
	{
		ret = default;
	}

	private static RenderTexture GetTemporary_Internal_Injected(ref RenderTextureDescriptor desc)
	{
		return null;
	}
}
