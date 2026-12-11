using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class Texture : Object
{
	public static readonly int GenerateAllMips;

	public int mipmapCount => 0;

	public virtual int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual bool isReadable => false;

	public TextureWrapMode wrapMode
	{
		get
		{
			return TextureWrapMode.Repeat;
		}
		set
		{
		}
	}

	public Vector2 texelSize => default;

	internal ColorSpace activeTextureColorSpace
	{
		[UnityEngine.Bindings.VisibleToOtherModules]
		get
		{
			return ColorSpace.Gamma;
		}
	}

	protected Texture()
	{
	}

	private int GetDataWidth()
	{
		return 0;
	}

	private int GetDataHeight()
	{
		return 0;
	}

	[UnityEngine.Bindings.NativeMethod]
	private int Internal_GetActiveTextureColorSpace()
	{
		return 0;
	}

	internal int GetPixelDataSize(int mipLevel, int element = 0)
	{
		return 0;
	}

	internal int GetPixelDataOffset(int mipLevel, int element = 0)
	{
		return 0;
	}

	internal bool ValidateFormat(TextureFormat format)
	{
		return false;
	}

	internal bool ValidateFormat(GraphicsFormat format, FormatUsage usage)
	{
		return false;
	}

	internal UnityException CreateNonReadableException(Texture t)
	{
		return null;
	}

	[SpecialName]
	private void get_texelSize_Injected(out Vector2 ret)
	{
		ret = default;
	}
}
