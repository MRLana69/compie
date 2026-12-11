using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class PlanarRealtimeReflection : MonoBehaviour
{
	public bool m_DisablePixelLights;

	public int m_TextureResolution;

	public float m_clipPlaneOffset;

	private float m_finalClipPlaneOffset;

	public float m_AlphaOverwrite;

	public bool m_ColorReflection;

	public Shader m_RenderCamShader;

	public bool m_NormalsFromMesh;

	public bool m_BaseClipOffsetFromMesh;

	public bool m_BaseClipOffsetFromMeshInverted;

	private Vector3 m_calculatedNormal;

	public LayerMask m_ReflectLayers;

	private Hashtable m_ReflectionCameras;

	private Camera reflectionCamera;

	private RenderTexture m_ReflectionTexture;

	private int m_OldReflectionTextureSize;

	private static bool s_InsideRendering;

	public void OnWillRenderObject()
	{
	}

	private void OnDisable()
	{
	}

	private void UpdateCameraModes(Camera src, Camera dest)
	{
	}

	private void CreateSurfaceObjects(Camera currentCamera, out Camera reflectionCamera)
	{
		reflectionCamera = null;
	}

	private static float sgn(float a)
	{
		return 0f;
	}

	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
	{
		return default;
	}

	private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
	{
	}

	private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
	{
	}
}
