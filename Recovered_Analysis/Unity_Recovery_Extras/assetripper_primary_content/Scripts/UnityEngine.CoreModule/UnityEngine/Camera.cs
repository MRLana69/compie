using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class Camera : Behaviour
{
	internal enum ProjectionMatrixMode
	{
		Explicit = 0,
		Implicit = 1,
		PhysicalPropertiesBased = 2
	}

	public enum GateFitMode
	{
		Vertical = 1,
		Horizontal = 2,
		Fill = 3,
		Overscan = 4,
		None = 0
	}

	public struct GateFitParameters
	{
		public GateFitMode mode { get; }

		public float aspect { get; }
	}

	public enum StereoscopicEye
	{
		Left = 0,
		Right = 1
	}

	public enum MonoOrStereoscopicEye
	{
		Left = 0,
		Right = 1,
		Mono = 2
	}

	public enum RenderRequestMode
	{
		None = 0,
		ObjectId = 1,
		Depth = 2,
		VertexNormal = 3,
		WorldPosition = 4,
		EntityId = 5,
		BaseColor = 6,
		SpecularColor = 7,
		Metallic = 8,
		Emission = 9,
		Normal = 10,
		Smoothness = 11,
		Occlusion = 12,
		DiffuseColor = 13
	}

	public enum RenderRequestOutputSpace
	{
		ScreenSpace = -1,
		UV0 = 0,
		UV1 = 1,
		UV2 = 2,
		UV3 = 3,
		UV4 = 4,
		UV5 = 5,
		UV6 = 6,
		UV7 = 7,
		UV8 = 8
	}

	public struct RenderRequest
	{
		private readonly RenderRequestMode m_CameraRenderMode;

		private readonly RenderTexture m_ResultRT;

		private readonly RenderRequestOutputSpace m_OutputSpace;
	}

	public delegate void CameraCallback(Camera cam);

	public static CameraCallback onPreCull;

	public static CameraCallback onPreRender;

	public static CameraCallback onPostRender;

	[UnityEngine.Bindings.NativeProperty]
	public float nearClipPlane
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public float farClipPlane
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public float fieldOfView
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public RenderingPath renderingPath
	{
		get
		{
			return RenderingPath.VertexLit;
		}
		set
		{
		}
	}

	public RenderingPath actualRenderingPath => RenderingPath.VertexLit;

	public bool allowHDR
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool allowMSAA
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool allowDynamicResolution
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool forceIntoRenderTexture
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public float orthographicSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool orthographic
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public OpaqueSortMode opaqueSortMode
	{
		get
		{
			return OpaqueSortMode.Default;
		}
		set
		{
		}
	}

	public TransparencySortMode transparencySortMode
	{
		get
		{
			return TransparencySortMode.Default;
		}
		set
		{
		}
	}

	public Vector3 transparencySortAxis
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float depth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float aspect
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 velocity => default;

	public int cullingMask
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int eventMask
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool layerCullSpherical
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CameraType cameraType
	{
		get
		{
			return (CameraType)0;
		}
		set
		{
		}
	}

	public ulong overrideSceneCullingMask
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	internal ulong sceneCullingMask => 0uL;

	public float[] layerCullDistances
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal static int PreviewCullingLayer
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public bool useOcclusionCulling
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Matrix4x4 cullingMatrix
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Color backgroundColor
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public CameraClearFlags clearFlags
	{
		get
		{
			return (CameraClearFlags)0;
		}
		set
		{
		}
	}

	public DepthTextureMode depthTextureMode
	{
		get
		{
			return DepthTextureMode.None;
		}
		set
		{
		}
	}

	public bool clearStencilAfterLightingPass
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal ProjectionMatrixMode projectionMatrixMode => ProjectionMatrixMode.Explicit;

	public bool usePhysicalProperties
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Vector2 sensorSize
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 lensShift
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float focalLength
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public GateFitMode gateFit
	{
		get
		{
			return GateFitMode.None;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public Rect rect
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
	public Rect pixelRect
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int pixelWidth
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public int pixelHeight
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public int scaledPixelWidth
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public int scaledPixelHeight
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return 0;
		}
	}

	public RenderTexture targetTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RenderTexture activeTexture => null;

	public int targetDisplay
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Matrix4x4 cameraToWorldMatrix => default;

	public Matrix4x4 worldToCameraMatrix
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Matrix4x4 projectionMatrix
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Matrix4x4 nonJitteredProjectionMatrix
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
	public bool useJitteredProjectionMatrixForTransparentRendering
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Matrix4x4 previousViewProjectionMatrix => default;

	public static Camera main
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public static Camera current
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return null;
		}
	}

	public Scene scene
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return default;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public bool stereoEnabled => false;

	public float stereoSeparation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float stereoConvergence
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool areVRStereoViewMatricesWithinSingleCullTolerance => false;

	public StereoTargetEyeMask stereoTargetEye
	{
		get
		{
			return StereoTargetEyeMask.None;
		}
		set
		{
		}
	}

	public MonoOrStereoscopicEye stereoActiveEye
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return MonoOrStereoscopicEye.Left;
		}
	}

	public static int allCamerasCount => 0;

	public static Camera[] allCameras => null;

	public int commandBufferCount => 0;

	public void Reset()
	{
	}

	public void ResetTransparencySortSettings()
	{
	}

	public void ResetAspect()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private float[] GetLayerCullDistances()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetLayerCullDistances(float[] d)
	{
	}

	public void ResetCullingMatrix()
	{
	}

	public void SetReplacementShader(Shader shader, string replacementTag)
	{
	}

	public void ResetReplacementShader()
	{
	}

	public float GetGateFittedFieldOfView()
	{
		return 0f;
	}

	public Vector2 GetGateFittedLensShift()
	{
		return default;
	}

	internal Vector3 GetLocalSpaceAim()
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetTargetBuffersImpl(RenderBuffer color, RenderBuffer depth)
	{
	}

	public void SetTargetBuffers(RenderBuffer colorBuffer, RenderBuffer depthBuffer)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SetTargetBuffersMRTImpl(RenderBuffer[] color, RenderBuffer depth)
	{
	}

	public void SetTargetBuffers(RenderBuffer[] colorBuffer, RenderBuffer depthBuffer)
	{
	}

	internal string[] GetCameraBufferWarnings()
	{
		return null;
	}

	public void ResetWorldToCameraMatrix()
	{
	}

	public void ResetProjectionMatrix()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public Matrix4x4 CalculateObliqueMatrix(Vector4 clipPlane)
	{
		return default;
	}

	public Vector3 WorldToScreenPoint(Vector3 position, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Vector3 WorldToViewportPoint(Vector3 position, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Vector3 ViewportToWorldPoint(Vector3 position, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Vector3 ScreenToWorldPoint(Vector3 position, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Vector3 WorldToScreenPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 WorldToViewportPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 ViewportToWorldPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 ScreenToWorldPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 ScreenToViewportPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 ViewportToScreenPoint(Vector3 position)
	{
		return default;
	}

	internal Vector2 GetFrustumPlaneSizeAt(float distance)
	{
		return default;
	}

	private Ray ViewportPointToRay(Vector2 pos, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Ray ViewportPointToRay(Vector3 pos, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Ray ViewportPointToRay(Vector3 pos)
	{
		return default;
	}

	private Ray ScreenPointToRay(Vector2 pos, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Ray ScreenPointToRay(Vector3 pos, MonoOrStereoscopicEye eye)
	{
		return default;
	}

	public Ray ScreenPointToRay(Vector3 pos)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void CalculateFrustumCornersInternal(Rect viewport, float z, MonoOrStereoscopicEye eye, [Out] Vector3[] outCorners)
	{
	}

	public void CalculateFrustumCorners(Rect viewport, float z, MonoOrStereoscopicEye eye, Vector3[] outCorners)
	{
	}

	private static void CalculateProjectionMatrixFromPhysicalPropertiesInternal(out Matrix4x4 output, float focalLength, Vector2 sensorSize, Vector2 lensShift, float nearClip, float farClip, float gateAspect, GateFitMode gateFitMode)
	{
		output = default;
	}

	public static void CalculateProjectionMatrixFromPhysicalProperties(out Matrix4x4 output, float focalLength, Vector2 sensorSize, Vector2 lensShift, float nearClip, float farClip, GateFitParameters gateFitParameters = default(GateFitParameters))
	{
		output = default;
	}

	public static float FocalLengthToFieldOfView(float focalLength, float sensorSize)
	{
		return 0f;
	}

	public static float FieldOfViewToFocalLength(float fieldOfView, float sensorSize)
	{
		return 0f;
	}

	public static float HorizontalToVerticalFieldOfView(float horizontalFieldOfView, float aspectRatio)
	{
		return 0f;
	}

	public static float VerticalToHorizontalFieldOfView(float verticalFieldOfView, float aspectRatio)
	{
		return 0f;
	}

	public Matrix4x4 GetStereoNonJitteredProjectionMatrix(StereoscopicEye eye)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	public Matrix4x4 GetStereoViewMatrix(StereoscopicEye eye)
	{
		return default;
	}

	public void CopyStereoDeviceProjectionMatrixToNonJittered(StereoscopicEye eye)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public Matrix4x4 GetStereoProjectionMatrix(StereoscopicEye eye)
	{
		return default;
	}

	public void SetStereoProjectionMatrix(StereoscopicEye eye, Matrix4x4 matrix)
	{
	}

	public void ResetStereoProjectionMatrices()
	{
	}

	public void SetStereoViewMatrix(StereoscopicEye eye, Matrix4x4 matrix)
	{
	}

	public void ResetStereoViewMatrices()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetAllCamerasCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static int GetAllCamerasImpl([Out] Camera[] cam)
	{
		return 0;
	}

	public static int GetAllCameras(Camera[] cameras)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool RenderToCubemapImpl(Texture tex, int faceMask)
	{
		return false;
	}

	public bool RenderToCubemap(Cubemap cubemap, int faceMask)
	{
		return false;
	}

	public bool RenderToCubemap(Cubemap cubemap)
	{
		return false;
	}

	public bool RenderToCubemap(RenderTexture cubemap, int faceMask)
	{
		return false;
	}

	public bool RenderToCubemap(RenderTexture cubemap)
	{
		return false;
	}

	private bool RenderToCubemapEyeImpl(RenderTexture cubemap, int faceMask, MonoOrStereoscopicEye stereoEye)
	{
		return false;
	}

	public bool RenderToCubemap(RenderTexture cubemap, int faceMask, MonoOrStereoscopicEye stereoEye)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Render()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void RenderWithShader(Shader shader, string replacementTag)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void RenderDontRestore()
	{
	}

	public void SubmitRenderRequests(List<RenderRequest> renderRequests)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void SubmitRenderRequestsInternal(object requests)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public static void SetupCurrent(Camera cur)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void CopyFrom(Camera other)
	{
	}

	public void RemoveCommandBuffers(CameraEvent evt)
	{
	}

	public void RemoveAllCommandBuffers()
	{
	}

	private void AddCommandBufferImpl(CameraEvent evt, CommandBuffer buffer)
	{
	}

	private void AddCommandBufferAsyncImpl(CameraEvent evt, CommandBuffer buffer, ComputeQueueType queueType)
	{
	}

	private void RemoveCommandBufferImpl(CameraEvent evt, CommandBuffer buffer)
	{
	}

	public void AddCommandBuffer(CameraEvent evt, CommandBuffer buffer)
	{
	}

	public void AddCommandBufferAsync(CameraEvent evt, CommandBuffer buffer, ComputeQueueType queueType)
	{
	}

	public void RemoveCommandBuffer(CameraEvent evt, CommandBuffer buffer)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public CommandBuffer[] GetCommandBuffers(CameraEvent evt)
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void FireOnPreCull(Camera cam)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void FireOnPreRender(Camera cam)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void FireOnPostRender(Camera cam)
	{
	}

	internal void OnlyUsedForTesting1()
	{
	}

	internal void OnlyUsedForTesting2()
	{
	}

	public bool TryGetCullingParameters(out ScriptableCullingParameters cullingParameters)
	{
		cullingParameters = default;
		return false;
	}

	public bool TryGetCullingParameters(bool stereoAware, out ScriptableCullingParameters cullingParameters)
	{
		cullingParameters = default;
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static bool GetCullingParameters_Internal(Camera camera, bool stereoAware, out ScriptableCullingParameters cullingParameters, int managedCullingParametersSize)
	{
		cullingParameters = default;
		return false;
	}

	[SpecialName]
	private void get_transparencySortAxis_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_transparencySortAxis_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_velocity_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_cullingMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_cullingMatrix_Injected(ref Matrix4x4 value)
	{
	}

	[SpecialName]
	private void get_backgroundColor_Injected(out Color ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_backgroundColor_Injected(ref Color value)
	{
	}

	[SpecialName]
	private void get_sensorSize_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_sensorSize_Injected(ref Vector2 value)
	{
	}

	[SpecialName]
	private void get_lensShift_Injected(out Vector2 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_lensShift_Injected(ref Vector2 value)
	{
	}

	private void GetGateFittedLensShift_Injected(out Vector2 ret)
	{
		ret = default;
	}

	private void GetLocalSpaceAim_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_rect_Injected(out Rect ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_rect_Injected(ref Rect value)
	{
	}

	[SpecialName]
	private void get_pixelRect_Injected(out Rect ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_pixelRect_Injected(ref Rect value)
	{
	}

	private void SetTargetBuffersImpl_Injected(ref RenderBuffer color, ref RenderBuffer depth)
	{
	}

	private void SetTargetBuffersMRTImpl_Injected(RenderBuffer[] color, ref RenderBuffer depth)
	{
	}

	[SpecialName]
	private void get_cameraToWorldMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_worldToCameraMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_worldToCameraMatrix_Injected(ref Matrix4x4 value)
	{
	}

	[SpecialName]
	private void get_projectionMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_projectionMatrix_Injected(ref Matrix4x4 value)
	{
	}

	[SpecialName]
	private void get_nonJitteredProjectionMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_nonJitteredProjectionMatrix_Injected(ref Matrix4x4 value)
	{
	}

	[SpecialName]
	private void get_previousViewProjectionMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	private void CalculateObliqueMatrix_Injected(ref Vector4 clipPlane, out Matrix4x4 ret)
	{
		ret = default;
	}

	private void WorldToScreenPoint_Injected(ref Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret)
	{
		ret = default;
	}

	private void WorldToViewportPoint_Injected(ref Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret)
	{
		ret = default;
	}

	private void ViewportToWorldPoint_Injected(ref Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret)
	{
		ret = default;
	}

	private void ScreenToWorldPoint_Injected(ref Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret)
	{
		ret = default;
	}

	private void ScreenToViewportPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	private void ViewportToScreenPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	private void GetFrustumPlaneSizeAt_Injected(float distance, out Vector2 ret)
	{
		ret = default;
	}

	private void ViewportPointToRay_Injected(ref Vector2 pos, MonoOrStereoscopicEye eye, out Ray ret)
	{
		ret = default;
	}

	private void ScreenPointToRay_Injected(ref Vector2 pos, MonoOrStereoscopicEye eye, out Ray ret)
	{
		ret = default;
	}

	private void CalculateFrustumCornersInternal_Injected(ref Rect viewport, float z, MonoOrStereoscopicEye eye, [Out] Vector3[] outCorners)
	{
	}

	private static void CalculateProjectionMatrixFromPhysicalPropertiesInternal_Injected(out Matrix4x4 output, float focalLength, ref Vector2 sensorSize, ref Vector2 lensShift, float nearClip, float farClip, float gateAspect, GateFitMode gateFitMode)
	{
		output = default;
	}

	[SpecialName]
	private void get_scene_Injected(out Scene ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_scene_Injected(ref Scene value)
	{
	}

	private void GetStereoNonJitteredProjectionMatrix_Injected(StereoscopicEye eye, out Matrix4x4 ret)
	{
		ret = default;
	}

	private void GetStereoViewMatrix_Injected(StereoscopicEye eye, out Matrix4x4 ret)
	{
		ret = default;
	}

	private void GetStereoProjectionMatrix_Injected(StereoscopicEye eye, out Matrix4x4 ret)
	{
		ret = default;
	}

	private void SetStereoProjectionMatrix_Injected(StereoscopicEye eye, ref Matrix4x4 matrix)
	{
	}

	private void SetStereoViewMatrix_Injected(StereoscopicEye eye, ref Matrix4x4 matrix)
	{
	}
}
