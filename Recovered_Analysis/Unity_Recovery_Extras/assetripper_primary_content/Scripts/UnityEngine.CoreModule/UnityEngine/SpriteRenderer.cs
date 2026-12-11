using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[UnityEngine.Bindings.NativeType]
public sealed class SpriteRenderer : Renderer
{
	internal bool shouldSupportTiling
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public Sprite sprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SpriteDrawMode drawMode
	{
		get
		{
			return SpriteDrawMode.Simple;
		}
		set
		{
		}
	}

	public Vector2 size
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float adaptiveModeThreshold
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public SpriteTileMode tileMode
	{
		get
		{
			return SpriteTileMode.Continuous;
		}
		set
		{
		}
	}

	public Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public SpriteMaskInteraction maskInteraction
	{
		get
		{
			return SpriteMaskInteraction.None;
		}
		set
		{
		}
	}

	public bool flipX
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool flipY
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public SpriteSortPoint spriteSortPoint
	{
		get
		{
			return SpriteSortPoint.Center;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeMethod]
	internal Bounds Internal_GetSpriteBounds(SpriteDrawMode mode)
	{
		return default;
	}

	internal Bounds GetSpriteBounds()
	{
		return default;
	}

	[SpecialName]
	private void get_size_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_size_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void get_color_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_color_Injected(ref Color value)
	{
	}

	private void Internal_GetSpriteBounds_Injected(SpriteDrawMode mode, out Bounds ret)
	{
		ret = default;
	}
}
