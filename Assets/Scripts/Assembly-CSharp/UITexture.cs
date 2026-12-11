using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class UITexture : UIBasicSprite
{
	[SerializeField]
	private Rect mRect;

	[SerializeField]
	private Texture mTexture;

	[SerializeField]
	private Shader mShader;

	[SerializeField]
	private Vector4 mBorder;

	[SerializeField]
	private bool mFixedAspect;

	[SerializeField]
	private float mPixelSize;

	private int mPMA;

	public override Texture mainTexture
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

	public override bool premultipliedAlpha => false;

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

	public Rect uvRect
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public override float pixelSize => 0f;

	public override Vector4 drawingDimensions => default;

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

	public bool applyGradient
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Color gradientTop
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color gradientBottom
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public void SetPixelSize(float f)
	{
	}

	public override void MakePixelPerfect()
	{
	}

	protected override void OnUpdate()
	{
	}

	public override void OnFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
	}
}
