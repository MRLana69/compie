using System.Collections.Generic;
using UI;
using UI.ModelCamera;
using UnityEngine;

public class RenderTextureManager : MonoBehaviour
{
	private const float CAMERA_Y_OFFSET = 10000f;

	private static RenderTextureManager _instance;

	[SerializeField]
	private GameObject _cameraPrefab;

	[SerializeField]
	private Transform _renderTextureCamerasRoot;

	private List<RenderTextureCamera> _renderTextureCameras;

	[SerializeField]
	private RenderTexture _renderTexturePrefab;

	public static RenderTextureManager instance => null;

	private void Awake()
	{
	}

	public RenderTexture GetRenderTextureFor(List<GameObject> renderTextureGos, UITexture targetUITexture = null, CameraSettings overrideCameraSettings = null, bool copySettings = true)
	{
		return null;
	}

	public void ReleaseTexture(RenderTexture texture)
	{
	}

	private RenderTextureCamera GetAvailableCamera(bool copySettings, UITexture targetUITexture)
	{
		return null;
	}

	private RenderTextureCamera CreateNewCamera()
	{
		return null;
	}

	private RenderTexture CreateRenderTexture(bool copySettings, UITexture targetUITexture = null)
	{
		return null;
	}

	private void CopyRenderTextureSettings(ref RenderTexture dst, RenderTexture src)
	{
	}
}
