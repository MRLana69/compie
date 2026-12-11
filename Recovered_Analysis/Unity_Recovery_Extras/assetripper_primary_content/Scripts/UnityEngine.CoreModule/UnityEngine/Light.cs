using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class Light : Behaviour
{
	private int m_BakedIndex;

	[UnityEngine.Bindings.NativeProperty]
	public LightType type => LightType.Spot;

	public float spotAngle => 0f;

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

	public float intensity
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float bounceIntensity => 0f;

	public float range => 0f;

	public LightBakingOutput bakingOutput => default;

	public LightShadows shadows
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return LightShadows.None;
		}
	}

	public float shadowStrength
	{
		get
		{
			return 0f;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public float cookieSize => 0f;

	public Texture cookie => null;

	[SpecialName]
	private void get_color_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_color_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void get_bakingOutput_Injected(out LightBakingOutput ret)
	{
		ret = default;
	}
}
