using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public abstract class UIBasicSprite : UIWidget
{
	public enum Type
	{
		Simple = 0,
		Sliced = 1,
		Tiled = 2,
		Filled = 3,
		Advanced = 4,
		SlicedFilled = 5
	}

	public enum FillDirection
	{
		Horizontal = 0,
		Vertical = 1,
		Radial90 = 2,
		Radial180 = 3,
		Radial360 = 4
	}

	public enum AdvancedType
	{
		Invisible = 0,
		Sliced = 1,
		Tiled = 2
	}

	public enum Flip
	{
		Nothing = 0,
		Horizontally = 1,
		Vertically = 2,
		Both = 3
	}

	[HideInInspector]
	[SerializeField]
	protected Type mType;

	[HideInInspector]
	[SerializeField]
	protected FillDirection mFillDirection;

	[HideInInspector]
	[SerializeField]
	protected float mFillAmount;

	[SerializeField]
	[HideInInspector]
	protected bool mInvert;

	[HideInInspector]
	[SerializeField]
	protected Flip mFlip;

	[HideInInspector]
	[SerializeField]
	protected bool mApplyGradient;

	[HideInInspector]
	[SerializeField]
	protected Color mGradientTop;

	[SerializeField]
	[HideInInspector]
	protected Color mGradientBottom;

	[NonSerialized]
	private Rect mInnerUV;

	[NonSerialized]
	private Rect mOuterUV;

	public AdvancedType centerType;

	public AdvancedType leftType;

	public AdvancedType rightType;

	public AdvancedType bottomType;

	public AdvancedType topType;

	protected static Vector2[] mTempPos;

	protected static Vector2[] mTempUVs;

	public virtual Type type
	{
		get
		{
			return Type.Simple;
		}
		set
		{
		}
	}

	public Flip flip
	{
		get
		{
			return Flip.Nothing;
		}
		set
		{
		}
	}

	public FillDirection fillDirection
	{
		get
		{
			return FillDirection.Horizontal;
		}
		set
		{
		}
	}

	public float fillAmount
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override int minWidth => 0;

	public override int minHeight => 0;

	public bool invert
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool hasBorder => false;

	public virtual bool premultipliedAlpha => false;

	public virtual float pixelSize => 0f;

	protected virtual Vector4 padding => default;

	private Vector4 drawingUVs => default;

	protected Color drawingColor => default;

	protected void Fill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols, Rect outer, Rect inner)
	{
	}

	private void SimpleFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}

	private void SlicedFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}

	[DebuggerHidden]
	[DebuggerStepThrough]
	private void AddVertexColours(List<Color> cols, ref Color color, int x, int y)
	{
	}

	private void TiledFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}

	private void FilledFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}

	private void FilledSlicedFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}

	private void AdvancedFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}

	private static bool RadialCut(Vector2[] xy, Vector2[] uv, float fill, bool invert, int corner)
	{
		return false;
	}

	private static void RadialCut(Vector2[] xy, float cos, float sin, bool invert, int corner)
	{
	}

	private void Fill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols, float v0x, float v1x, float v0y, float v1y, float u0x, float u1x, float u0y, float u1y, Color col, int x, int y)
	{
	}
}
