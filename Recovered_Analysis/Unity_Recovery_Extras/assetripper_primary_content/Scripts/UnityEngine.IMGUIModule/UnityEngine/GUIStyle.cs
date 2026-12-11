using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public sealed class GUIStyle
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	[NonSerialized]
	private GUIStyleState m_Normal;

	[NonSerialized]
	private GUIStyleState m_Hover;

	[NonSerialized]
	private GUIStyleState m_Active;

	[NonSerialized]
	private GUIStyleState m_Focused;

	[NonSerialized]
	private GUIStyleState m_OnNormal;

	[NonSerialized]
	private GUIStyleState m_OnHover;

	[NonSerialized]
	private GUIStyleState m_OnActive;

	[NonSerialized]
	private GUIStyleState m_OnFocused;

	[NonSerialized]
	private RectOffset m_Border;

	[NonSerialized]
	private RectOffset m_Padding;

	[NonSerialized]
	private RectOffset m_Margin;

	[NonSerialized]
	private RectOffset m_Overflow;

	[NonSerialized]
	private string m_Name;

	internal static bool showKeyboardFocus;

	private static GUIStyle s_None;

	[UnityEngine.Bindings.NativeProperty]
	internal string rawName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public Font font => null;

	[UnityEngine.Bindings.NativeProperty]
	public ImagePosition imagePosition => ImagePosition.ImageLeft;

	[UnityEngine.Bindings.NativeProperty]
	public bool wordWrap => false;

	[UnityEngine.Bindings.NativeProperty]
	public Vector2 contentOffset
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public float fixedWidth => 0f;

	[UnityEngine.Bindings.NativeProperty]
	public float fixedHeight => 0f;

	[UnityEngine.Bindings.NativeProperty]
	public bool stretchWidth
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool stretchHeight
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	internal Vector2 Internal_clipOffset
	{
		set
		{
		}
	}

	public string name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public GUIStyleState normal => null;

	public RectOffset margin => null;

	public RectOffset padding => null;

	public float lineHeight => 0f;

	public static GUIStyle none => null;

	public bool isHeightDependantOnWidth => false;

	[UnityEngine.Bindings.FreeFunction]
	private static IntPtr Internal_Create(GUIStyle self)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Destroy(IntPtr self)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private IntPtr GetStyleStatePtr(int idx)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private IntPtr GetRectOffsetPtr(int idx)
	{
		return (IntPtr)0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static float Internal_GetLineHeight(IntPtr target)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void Internal_DrawCursor(Rect position, GUIContent content, int pos, Color cursorColor)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void Internal_DrawWithTextSelection(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, Color cursorColor, Color selectionColor)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Vector2 Internal_GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal int Internal_GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal string Internal_GetSelectedRenderedText(Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Vector2 Internal_CalcSize(GUIContent content)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal Vector2 Internal_CalcSizeWithConstraints(GUIContent content, Vector2 maxSize)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private float Internal_CalcHeight(GUIContent content, float width)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Vector2 Internal_CalcMinMaxWidth(GUIContent content)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static void SetMouseTooltip(string tooltip, Rect screenRect)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static bool IsTooltipActive(string tooltip)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static float Internal_GetCursorFlashOffset()
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal static void SetDefaultFont(Font font)
	{
	}

	~GUIStyle()
	{
	}

	public void Draw(Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void Draw(Rect position, GUIContent content, int controlID, bool on)
	{
	}

	public void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover)
	{
	}

	private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	public void DrawCursor(Rect position, GUIContent content, int controlID, int character)
	{
	}

	internal void DrawWithTextSelection(Rect position, GUIContent content, bool isActive, bool hasKeyboardFocus, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition, Color selectionColor)
	{
	}

	internal void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition)
	{
	}

	public void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter)
	{
	}

	public Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex)
	{
		return default;
	}

	public int GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition)
	{
		return 0;
	}

	public Vector2 CalcSize(GUIContent content)
	{
		return default;
	}

	internal Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints)
	{
		return default;
	}

	public float CalcHeight(GUIContent content, float width)
	{
		return 0f;
	}

	public void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth)
	{
		minWidth = default;
		maxWidth = default;
	}

	public override string ToString()
	{
		return null;
	}

	[SpecialName]
	private void get_contentOffset_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_contentOffset_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void set_Internal_clipOffset_Injected(ref Vector2 value)
	{
	}

	private void Internal_Draw_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus)
	{
	}

	private void Internal_Draw2_Injected(ref Rect position, GUIContent content, int controlID, bool on)
	{
	}

	private void Internal_DrawCursor_Injected(ref Rect position, GUIContent content, int pos, ref Color cursorColor)
	{
	}

	private void Internal_DrawWithTextSelection_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, ref Color cursorColor, ref Color selectionColor)
	{
	}

	private void Internal_GetCursorPixelPosition_Injected(ref Rect position, GUIContent content, int cursorStringIndex, out Vector2 ret)
	{
		ret = default;
	}

	private int Internal_GetCursorStringIndex_Injected(ref Rect position, GUIContent content, ref Vector2 cursorPixelPosition)
	{
		return 0;
	}

	private string Internal_GetSelectedRenderedText_Injected(ref Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex)
	{
		return null;
	}

	private void Internal_CalcSize_Injected(GUIContent content, out Vector2 ret)
	{
		ret = default;
	}

	private void Internal_CalcSizeWithConstraints_Injected(GUIContent content, ref Vector2 maxSize, out Vector2 ret)
	{
		ret = default;
	}

	private void Internal_CalcMinMaxWidth_Injected(GUIContent content, out Vector2 ret)
	{
		ret = default;
	}

	private static void SetMouseTooltip_Injected(string tooltip, ref Rect screenRect)
	{
	}
}
