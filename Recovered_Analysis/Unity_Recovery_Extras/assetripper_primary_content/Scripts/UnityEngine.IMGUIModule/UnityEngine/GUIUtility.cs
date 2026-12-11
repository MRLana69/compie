using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

public class GUIUtility
{
	internal static int s_SkinMode;

	internal static int s_OriginalID;

	internal static Action takeCapture;

	internal static Action releaseCapture;

	internal static Func<int, IntPtr, bool> processEvent;

	internal static Func<Exception, bool> endContainerGUIFromException;

	internal static Action guiChanged;

	internal static Func<bool> s_HasCurrentWindowKeyFocusFunc;

	[UnityEngine.Bindings.NativeProperty]
	internal static float pixelsPerPoint => 0f;

	[UnityEngine.Bindings.NativeProperty]
	internal static int guiDepth => 0;

	internal static bool textFieldInput
	{
		set
		{
		}
	}

	public static string systemCopyBuffer
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	internal static string compositionString => null;

	internal static Vector2 compositionCursorPos
	{
		set
		{
		}
	}

	internal static bool guiIsExiting { set; }

	public static int hotControl
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int keyboardControl
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int GetControlID(int hint, FocusType focusType, Rect rect)
	{
		return 0;
	}

	private static int Internal_GetHotControl()
	{
		return 0;
	}

	private static int Internal_GetKeyboardControl()
	{
		return 0;
	}

	private static void Internal_SetHotControl(int value)
	{
	}

	private static void Internal_SetKeyboardControl(int value)
	{
	}

	private static object Internal_GetDefaultSkin(int skinMode)
	{
		return null;
	}

	private static void Internal_ExitGUI()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void MarkGUIChanged()
	{
	}

	public static int GetControlID(FocusType focus)
	{
		return 0;
	}

	public static int GetControlID(int hint, FocusType focus)
	{
		return 0;
	}

	public static object GetStateObject(Type t, int controlID)
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void TakeCapture()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void RemoveCapture()
	{
	}

	internal static bool HasKeyFocus(int controlID)
	{
		return false;
	}

	internal static GUISkin GetDefaultSkin()
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void ProcessEvent(int instanceID, IntPtr nativeEventPtr, out bool result)
	{
		result = default;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void EndGUI(int layoutType)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static bool EndGUIFromException(Exception exception)
	{
		return false;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static bool EndContainerGUIFromException(Exception exception)
	{
		return false;
	}

	internal static void ResetGlobalState()
	{
	}

	internal static bool IsExitGUIException(Exception exception)
	{
		return false;
	}

	internal static bool ShouldRethrowException(Exception exception)
	{
		return false;
	}

	internal static void CheckOnGUI()
	{
	}

	internal static bool HitTest(Rect rect, Vector2 point, int offset)
	{
		return false;
	}

	internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice)
	{
		return false;
	}

	internal static bool HitTest(Rect rect, Event evt)
	{
		return false;
	}

	private static int GetControlID_Injected(int hint, FocusType focusType, ref Rect rect)
	{
		return 0;
	}

	[SpecialName]
	private static void set_compositionCursorPos_Injected(ref Vector2 value)
	{
	}
}
