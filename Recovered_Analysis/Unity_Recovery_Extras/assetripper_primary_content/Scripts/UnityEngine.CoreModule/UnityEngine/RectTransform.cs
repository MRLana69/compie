using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class RectTransform : Transform
{
	public enum Edge
	{
		Left = 0,
		Right = 1,
		Top = 2,
		Bottom = 3
	}

	public enum Axis
	{
		Horizontal = 0,
		Vertical = 1
	}

	public delegate void ReapplyDrivenProperties(RectTransform driven);

	[CompilerGenerated]
	private static ReapplyDrivenProperties m_reapplyDrivenProperties;

	public Rect rect => default;

	public Vector2 anchorMin
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 anchorMax
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 anchoredPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 sizeDelta
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 pivot
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 anchoredPosition3D
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 offsetMin
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 offsetMax
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal Object drivenByObject
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal DrivenTransformProperties drivenProperties
	{
		get
		{
			return DrivenTransformProperties.None;
		}
		set
		{
		}
	}

	public static event ReapplyDrivenProperties reapplyDrivenProperties
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	[UnityEngine.Bindings.NativeMethod]
	public void ForceUpdateRectTransforms()
	{
	}

	public void GetLocalCorners(Vector3[] fourCornersArray)
	{
	}

	public void GetWorldCorners(Vector3[] fourCornersArray)
	{
	}

	public void SetInsetAndSizeFromParentEdge(Edge edge, float inset, float size)
	{
	}

	public void SetSizeWithCurrentAnchors(Axis axis, float size)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void SendReapplyDrivenProperties(RectTransform driven)
	{
	}

	internal Rect GetRectInParentSpace()
	{
		return default;
	}

	private Vector2 GetParentSize()
	{
		return default;
	}

	[SpecialName]
	private void get_rect_Injected(out Rect ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_anchorMin_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_anchorMin_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void get_anchorMax_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_anchorMax_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void get_anchoredPosition_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_anchoredPosition_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void get_sizeDelta_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_sizeDelta_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void get_pivot_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_pivot_Injected(ref Vector2 value)
	{
	}
}
