using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class TrailRenderer : Renderer
{
	[Obsolete]
	public int numPositions => 0;

	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float startWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float endWidth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float widthMultiplier
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool autodestruct
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool emitting
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int numCornerVertices
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int numCapVertices
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float minVertexDistance
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Color startColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color endColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public int positionCount => 0;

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

	public bool generateLightingData
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public LineTextureMode textureMode
	{
		get
		{
			return LineTextureMode.Stretch;
		}
		set
		{
		}
	}

	public LineAlignment alignment
	{
		get
		{
			return LineAlignment.View;
		}
		set
		{
		}
	}

	public AnimationCurve widthCurve
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Gradient colorGradient
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void SetPosition(int index, Vector3 position)
	{
	}

	public Vector3 GetPosition(int index)
	{
		return default;
	}

	public void Clear()
	{
	}

	public void BakeMesh(Mesh mesh, bool useTransform = false)
	{
	}

	public void BakeMesh(Mesh mesh, Camera camera, bool useTransform = false)
	{
	}

	private AnimationCurve GetWidthCurveCopy()
	{
		return null;
	}

	private void SetWidthCurve(AnimationCurve curve)
	{
	}

	private Gradient GetColorGradientCopy()
	{
		return null;
	}

	private void SetColorGradient(Gradient curve)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetPositions([Out] Vector3[] positions)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetPositions(Vector3[] positions)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void AddPosition(Vector3 position)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void AddPositions(Vector3[] positions)
	{
	}

	public void SetPositions(NativeArray<Vector3> positions)
	{
	}

	public void SetPositions(NativeSlice<Vector3> positions)
	{
	}

	public int GetPositions([Out] NativeArray<Vector3> positions)
	{
		return 0;
	}

	public int GetPositions([Out] NativeSlice<Vector3> positions)
	{
		return 0;
	}

	public void AddPositions([Out] NativeArray<Vector3> positions)
	{
	}

	public void AddPositions([Out] NativeSlice<Vector3> positions)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetPositionsWithNativeContainer(IntPtr positions, int count)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private int GetPositionsWithNativeContainer(IntPtr positions, int length)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void AddPositionsWithNativeContainer(IntPtr positions, int length)
	{
	}

	[SpecialName]
	private void get_startColor_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_startColor_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void get_endColor_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_endColor_Injected(ref Color value)
	{
	}

	private void SetPosition_Injected(int index, ref Vector3 position)
	{
	}

	private void GetPosition_Injected(int index, out Vector3 ret)
	{
		ret = default;
	}

	private void AddPosition_Injected(ref Vector3 position)
	{
	}
}
