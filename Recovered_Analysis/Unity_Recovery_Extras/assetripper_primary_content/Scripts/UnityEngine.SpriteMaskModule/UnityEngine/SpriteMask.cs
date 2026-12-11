using UnityEngine.Bindings;

namespace UnityEngine;

[UnityEngine.RejectDragAndDropMaterial]
[UnityEngine.Bindings.NativeType]
public sealed class SpriteMask : Renderer
{
	public int frontSortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int frontSortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int backSortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int backSortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float alphaCutoff
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Sprite sprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool isCustomRangeActive
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
		[UnityEngine.Bindings.NativeMethod]
		set
		{
		}
	}

	public SpriteSortPoint spriteSortPoint
	{
		get
		{
			return SpriteSortPoint.Center;
		}
		set
		{
		}
	}

	internal Bounds GetSpriteBounds()
	{
		return default;
	}

	private void GetSpriteBounds_Injected(out Bounds ret)
	{
		ret = default;
	}
}
