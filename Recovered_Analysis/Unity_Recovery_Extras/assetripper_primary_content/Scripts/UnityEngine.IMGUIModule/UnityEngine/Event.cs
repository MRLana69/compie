using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
public sealed class Event
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	private static Event s_Current;

	private static Event s_MasterEvent;

	[UnityEngine.Bindings.NativeProperty]
	public EventType rawType => EventType.MouseDown;

	[UnityEngine.Bindings.NativeProperty]
	public Vector2 mousePosition => default;

	[UnityEngine.Bindings.NativeProperty]
	public Vector2 delta => default;

	[UnityEngine.Bindings.NativeProperty]
	public PointerType pointerType => PointerType.Mouse;

	[UnityEngine.Bindings.NativeProperty]
	public EventModifiers modifiers
	{
		get
		{
			return EventModifiers.None;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int clickCount => 0;

	[UnityEngine.Bindings.NativeProperty]
	public char character
	{
		get
		{
			return '\0';
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public KeyCode keyCode
	{
		get
		{
			return KeyCode.None;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int displayIndex
	{
		set
		{
		}
	}

	public EventType type
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return EventType.MouseDown;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public string commandName
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public bool shift => false;

	public bool control => false;

	public bool alt => false;

	public bool command => false;

	public static Event current => null;

	public bool isKey => false;

	public bool isMouse => false;

	internal bool isDirectManipulationDevice => false;

	[UnityEngine.Bindings.NativeMethod]
	private void Internal_Use()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static IntPtr Internal_Create(int displayIndex)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Destroy(IntPtr ptr)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public EventType GetTypeForControl(int controlID)
	{
		return EventType.MouseDown;
	}

	public static bool PopEvent(Event outEvent)
	{
		return false;
	}

	private static void Internal_SetNativeEvent(IntPtr ptr)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void Internal_MakeMasterEventCurrent(int displayIndex)
	{
	}

	public Event()
	{
	}

	public Event(int displayIndex)
	{
	}

	~Event()
	{
	}

	public static Event KeyboardEvent(string key)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public void Use()
	{
	}

	[SpecialName]
	private void get_mousePosition_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_delta_Injected(out Vector2 ret)
	{
		ret = default;
	}
}
