using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UnityEngine.Scripting.UsedByNativeCode]
public struct CameraProperties : IEquatable<CameraProperties>
{
	[StructLayout((LayoutKind)0, Size = 96)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct _003Cm_ShadowCullPlanes_003Ee__FixedBuffer
	{
		public byte FixedElementField;
	}

	[StructLayout((LayoutKind)0, Size = 96)]
	[CompilerGenerated]
	[UnsafeValueType]
	public struct _003Cm_CameraCullPlanes_003Ee__FixedBuffer
	{
		public byte FixedElementField;
	}

	[StructLayout((LayoutKind)0, Size = 128)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct _003ClayerCullDistances_003Ee__FixedBuffer
	{
		public float FixedElementField;
	}

	private Rect screenRect;

	private Vector3 viewDir;

	private float projectionNear;

	private float projectionFar;

	private float cameraNear;

	private float cameraFar;

	private float cameraAspect;

	private Matrix4x4 cameraToWorld;

	private Matrix4x4 actualWorldToClip;

	private Matrix4x4 cameraClipToWorld;

	private Matrix4x4 cameraWorldToClip;

	private Matrix4x4 implicitProjection;

	private Matrix4x4 stereoWorldToClipLeft;

	private Matrix4x4 stereoWorldToClipRight;

	private Matrix4x4 worldToCamera;

	private Vector3 up;

	private Vector3 right;

	private Vector3 transformDirection;

	private Vector3 cameraEuler;

	private Vector3 velocity;

	private float farPlaneWorldSpaceLength;

	private uint rendererCount;

	internal _003Cm_ShadowCullPlanes_003Ee__FixedBuffer m_ShadowCullPlanes;

	internal _003Cm_CameraCullPlanes_003Ee__FixedBuffer m_CameraCullPlanes;

	private float baseFarDistance;

	private Vector3 shadowCullCenter;

	internal _003ClayerCullDistances_003Ee__FixedBuffer layerCullDistances;

	private int layerCullSpherical;

	private CoreCameraValues coreCameraValues;

	private uint cameraType;

	private int projectionIsOblique;

	private int isImplicitProjectionMatrix;

	public Plane GetShadowCullingPlane(int index)
	{
		return default;
	}

	public Plane GetCameraCullingPlane(int index)
	{
		return default;
	}

	public bool Equals(CameraProperties other)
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
