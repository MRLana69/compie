using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public class Input
{
	[UnityEngine.Bindings.NativeThrows]
	public static Vector3 mousePosition => default;

	[UnityEngine.Bindings.NativeThrows]
	public static Vector2 mouseScrollDelta => default;

	public static IMECompositionMode imeCompositionMode
	{
		get
		{
			return IMECompositionMode.Auto;
		}
		set
		{
		}
	}

	public static string compositionString => null;

	public static Vector2 compositionCursorPos
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public static bool mousePresent
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
	}

	public static int touchCount
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public static bool touchSupported
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
	}

	public static Touch[] touches => null;

	[UnityEngine.Bindings.NativeThrows]
	private static bool GetKeyInt(KeyCode key)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static bool GetKeyDownInt(KeyCode key)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static float GetAxisRaw(string axisName)
	{
		return 0f;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static bool GetButtonDown(string buttonName)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static bool GetMouseButton(int button)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static bool GetMouseButtonDown(int button)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static bool GetMouseButtonUp(int button)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static Touch GetTouch(int index)
	{
		return default;
	}

	public static bool GetKey(KeyCode key)
	{
		return false;
	}

	public static bool GetKeyDown(KeyCode key)
	{
		return false;
	}

	private static void GetTouch_Injected(int index, out Touch ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_mousePosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_mouseScrollDelta_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_compositionCursorPos_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void set_compositionCursorPos_Injected(ref Vector2 value)
	{
	}
}
