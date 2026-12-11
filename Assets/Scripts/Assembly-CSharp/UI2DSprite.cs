using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class UI2DSprite : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private Sprite mSprite;

	[SerializeField]
	[HideInInspector]
	private Shader mShader;

	[SerializeField]
	[HideInInspector]
	private Vector4 mBorder;

	[SerializeField]
	[HideInInspector]
	private bool mFixedAspect;

	[SerializeField]
	[HideInInspector]
	private float mPixelSize;

	public Sprite nextSprite;

	[NonSerialized]
	private int mPMA;

	public Sprite sprite2D
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override Shader shader
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override Texture mainTexture => null;

	public bool fixedAspect
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool premultipliedAlpha => false;

	public override float pixelSize => 0f;

	public override Vector4 drawingDimensions => default;

	public override Vector4 border
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	protected override void OnUpdate()
	{
	}

	public override void MakePixelPerfect()
	{
	}

	public override void OnFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}
}
