using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class RenderSettings : Object
{
	[UnityEngine.Bindings.NativeProperty]
	public static bool fog
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public static float fogStartDistance
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public static float fogEndDistance
	{
		set
		{
		}
	}

	public static FogMode fogMode
	{
		set
		{
		}
	}

	public static Color fogColor
	{
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public static Material skybox
	{
		set
		{
		}
	}

	[SpecialName]
	private static void set_fogColor_Injected(ref Color value)
	{
	}
}
