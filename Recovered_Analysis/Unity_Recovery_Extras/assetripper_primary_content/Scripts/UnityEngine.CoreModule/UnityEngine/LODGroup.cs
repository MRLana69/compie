using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

public class LODGroup : Component
{
	public Vector3 localReferencePoint
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float size
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int lodCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public LODFadeMode fadeMode
	{
		get
		{
			return LODFadeMode.None;
		}
		set
		{
		}
	}

	public bool animateCrossFading
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static float crossFadeAnimationDuration
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	internal Vector3 worldReferencePoint => default;

	[UnityEngine.Bindings.FreeFunction]
	public void RecalculateBounds()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public LOD[] GetLODs()
	{
		return null;
	}

	[Obsolete]
	public void SetLODS(LOD[] lods)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetLODs(LOD[] lods)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void ForceLOD(int index)
	{
	}

	[SpecialName]
	private void get_localReferencePoint_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localReferencePoint_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_worldReferencePoint_Injected(out Vector3 ret)
	{
		ret = default;
	}
}
