using UnityEngine.Bindings;

namespace UnityEngine;

public class SkinnedMeshRenderer : Renderer
{
	public SkinQuality quality
	{
		get
		{
			return SkinQuality.Auto;
		}
		set
		{
		}
	}

	public bool updateWhenOffscreen
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool forceMatrixRecalculationPerRender
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Transform rootBone
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Transform[] bones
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
	public Mesh sharedMesh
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
	public bool skinnedMotionVectors
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Bounds localBounds
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float GetBlendShapeWeight(int index)
	{
		return 0f;
	}

	public void SetBlendShapeWeight(int index, float value)
	{
	}

	public void BakeMesh(Mesh mesh)
	{
	}

	public void BakeMesh(Mesh mesh, bool useScale)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private Bounds GetLocalAABB()
	{
		return default;
	}

	private void SetLocalAABB(Bounds b)
	{
	}

	private void GetLocalAABB_Injected(out Bounds ret)
	{
		ret = default;
	}

	private void SetLocalAABB_Injected(ref Bounds b)
	{
	}
}
