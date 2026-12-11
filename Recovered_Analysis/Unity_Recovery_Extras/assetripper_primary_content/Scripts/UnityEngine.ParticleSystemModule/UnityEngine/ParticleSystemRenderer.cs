using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class ParticleSystemRenderer : Renderer
{
	public ParticleSystemRenderSpace alignment
	{
		get
		{
			return ParticleSystemRenderSpace.View;
		}
		set
		{
		}
	}

	public ParticleSystemRenderMode renderMode
	{
		get
		{
			return ParticleSystemRenderMode.Billboard;
		}
		set
		{
		}
	}

	public ParticleSystemSortMode sortMode
	{
		get
		{
			return ParticleSystemSortMode.None;
		}
		set
		{
		}
	}

	public float lengthScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float velocityScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float cameraVelocityScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float normalDirection
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float shadowBias
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float sortingFudge
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float minParticleSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float maxParticleSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 pivot
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 flip
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public SpriteMaskInteraction maskInteraction
	{
		get
		{
			return SpriteMaskInteraction.None;
		}
		set
		{
		}
	}

	public Material trailMaterial
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool enableGPUInstancing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool allowRoll
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool freeformStretching
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool rotateWithStretchDirection
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Mesh mesh
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public int meshCount => 0;

	public int activeVertexStreamsCount => 0;

	[Obsolete]
	public void EnableVertexStreams(ParticleSystemVertexStreams streams)
	{
	}

	[Obsolete]
	public void DisableVertexStreams(ParticleSystemVertexStreams streams)
	{
	}

	[Obsolete]
	public bool AreVertexStreamsEnabled(ParticleSystemVertexStreams streams)
	{
		return false;
	}

	[Obsolete]
	public ParticleSystemVertexStreams GetEnabledVertexStreams(ParticleSystemVertexStreams streams)
	{
		return ParticleSystemVertexStreams.None;
	}

	[Obsolete]
	internal void Internal_SetVertexStreams(ParticleSystemVertexStreams streams, bool enabled)
	{
	}

	[Obsolete]
	internal ParticleSystemVertexStreams Internal_GetEnabledVertexStreams(ParticleSystemVertexStreams streams)
	{
		return ParticleSystemVertexStreams.None;
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Scripting.RequiredByNativeCode]
	public int GetMeshes([Out] Mesh[] meshes)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetMeshes(Mesh[] meshes, int size)
	{
	}

	public void SetMeshes(Mesh[] meshes)
	{
	}

	public void BakeMesh(Mesh mesh, bool useTransform = false)
	{
	}

	public void BakeMesh(Mesh mesh, Camera camera, bool useTransform = false)
	{
	}

	public void BakeTrailsMesh(Mesh mesh, bool useTransform = false)
	{
	}

	public void BakeTrailsMesh(Mesh mesh, Camera camera, bool useTransform = false)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetActiveVertexStreams(List<ParticleSystemVertexStream> streams)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void GetActiveVertexStreams(List<ParticleSystemVertexStream> streams)
	{
	}

	[SpecialName]
	private void get_pivot_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_pivot_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_flip_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_flip_Injected(ref Vector3 value)
	{
	}
}
