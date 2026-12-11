using UnityEngine.Bindings;

namespace UnityEngine.Experimental.Rendering;

public class GraphicsFormatUtility
{
	public static GraphicsFormat GetGraphicsFormat(TextureFormat format, bool isSRGB)
	{
		return GraphicsFormat.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static GraphicsFormat GetGraphicsFormat_Native_TextureFormat(TextureFormat format, bool isSRGB)
	{
		return GraphicsFormat.None;
	}

	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, bool isSRGB)
	{
		return GraphicsFormat.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static GraphicsFormat GetGraphicsFormat_Native_RenderTextureFormat(RenderTextureFormat format, bool isSRGB)
	{
		return GraphicsFormat.None;
	}

	public static GraphicsFormat GetGraphicsFormat(RenderTextureFormat format, RenderTextureReadWrite readWrite)
	{
		return GraphicsFormat.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static bool IsSRGBFormat(GraphicsFormat format)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static bool IsCompressedTextureFormat(TextureFormat format)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool CanDecompressFormat(GraphicsFormat format, bool wholeImage)
	{
		return false;
	}

	internal static bool CanDecompressFormat(GraphicsFormat format)
	{
		return false;
	}

	public static bool IsCrunchFormat(TextureFormat format)
	{
		return false;
	}
}
