using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public class MeshCollider : Collider
{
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

	public bool convex
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool inflateMesh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public MeshColliderCookingOptions cookingOptions
	{
		get
		{
			return MeshColliderCookingOptions.None;
		}
		set
		{
		}
	}

	[Obsolete]
	public float skinWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool smoothSphereCollisions
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}
