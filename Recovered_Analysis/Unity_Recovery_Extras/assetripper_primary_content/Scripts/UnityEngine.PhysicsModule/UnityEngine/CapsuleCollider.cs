using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public class CapsuleCollider : Collider
{
	public Vector3 center
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float radius
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float height
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int direction
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal Vector2 GetGlobalExtents()
	{
		return default;
	}

	internal Matrix4x4 CalculateTransform()
	{
		return default;
	}

	[SpecialName]
	private void get_center_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_center_Injected(ref Vector3 value)
	{
	}

	private void GetGlobalExtents_Injected(out Vector2 ret)
	{
		ret = default;
	}

	private void CalculateTransform_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}
}
