using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class Renderer : Component
{
	public Bounds bounds
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return default;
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

	public bool isVisible => false;

	public ShadowCastingMode shadowCastingMode
	{
		set
		{
		}
	}

	public bool receiveShadows
	{
		set
		{
		}
	}

	public int sortingLayerID
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int sortingOrder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Matrix4x4 localToWorldMatrix => default;

	public Material[] materials
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Material sharedMaterial
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Material[] sharedMaterials => null;

	[UnityEngine.Bindings.FreeFunction]
	private Material GetMaterial()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private Material GetSharedMaterial()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetMaterial(Material m)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private Material[] GetMaterialArray()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetMaterialArray(Material[] m)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	internal void Internal_GetPropertyBlock(MaterialPropertyBlock dest)
	{
	}

	public void GetPropertyBlock(MaterialPropertyBlock properties)
	{
	}

	private Material[] GetSharedMaterialArray()
	{
		return null;
	}

	[SpecialName]
	private void get_bounds_Injected(out Bounds ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}
}
