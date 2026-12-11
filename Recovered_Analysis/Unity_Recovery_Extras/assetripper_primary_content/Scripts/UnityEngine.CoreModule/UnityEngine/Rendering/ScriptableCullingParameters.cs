using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UnityEngine.Scripting.UsedByNativeCode]
public struct ScriptableCullingParameters : IEquatable<ScriptableCullingParameters>
{
	[StructLayout((LayoutKind)0, Size = 160)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct _003Cm_CullingPlanes_003Ee__FixedBuffer
	{
		public byte FixedElementField;
	}

	[StructLayout((LayoutKind)0, Size = 128)]
	[CompilerGenerated]
	[UnsafeValueType]
	public struct _003Cm_LayerFarCullDistances_003Ee__FixedBuffer
	{
		public float FixedElementField;
	}

	private int m_IsOrthographic;

	private LODParameters m_LODParameters;

	public static readonly int maximumCullingPlaneCount;

	internal _003Cm_CullingPlanes_003Ee__FixedBuffer m_CullingPlanes;

	private int m_CullingPlaneCount;

	private uint m_CullingMask;

	private ulong m_SceneMask;

	public static readonly int layerCount;

	internal _003Cm_LayerFarCullDistances_003Ee__FixedBuffer m_LayerFarCullDistances;

	private int m_LayerCull;

	private Matrix4x4 m_CullingMatrix;

	private Vector3 m_Origin;

	private float m_ShadowDistance;

	private CullingOptions m_CullingOptions;

	private ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria;

	private CameraProperties m_CameraProperties;

	private float m_AccurateOcclusionThreshold;

	private int m_MaximumPortalCullingJobs;

	private Matrix4x4 m_StereoViewMatrix;

	private Matrix4x4 m_StereoProjectionMatrix;

	private float m_StereoSeparationDistance;

	private int m_maximumVisibleLights;

	public int cullingPlaneCount => 0;

	public float GetLayerCullingDistance(int layerIndex)
	{
		return 0f;
	}

	public Plane GetCullingPlane(int index)
	{
		return default;
	}

	public bool Equals(ScriptableCullingParameters other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
