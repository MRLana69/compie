using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class Gizmos
{
	public static Color color
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeThrows]
	public static void DrawLine(Vector3 from, Vector3 to)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	public static void DrawWireSphere(Vector3 center, float radius)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	public static void DrawSphere(Vector3 center, float radius)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	public static void DrawWireCube(Vector3 center, Vector3 size)
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	public static void DrawCube(Vector3 center, Vector3 size)
	{
	}

	private static void DrawLine_Injected(ref Vector3 from, ref Vector3 to)
	{
	}

	private static void DrawWireSphere_Injected(ref Vector3 center, float radius)
	{
	}

	private static void DrawSphere_Injected(ref Vector3 center, float radius)
	{
	}

	private static void DrawWireCube_Injected(ref Vector3 center, ref Vector3 size)
	{
	}

	private static void DrawCube_Injected(ref Vector3 center, ref Vector3 size)
	{
	}

	[SpecialName]
	private static void get_color_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void set_color_Injected(ref Color value)
	{
	}
}
