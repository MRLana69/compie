using UnityEngine;

namespace UI.ModelCamera
{
	public class RenderTextureCamera
	{
		private GameObject _cameraGo;

		private readonly Camera _camera;

		public UnityEngine.RenderTexture renderTexture;

		public Camera camera => null;

		public bool isActive { get; private set; }

		public int cameraLayer => 0;

		public RenderTextureCamera(Camera camera, GameObject cameraGo)
		{
		}

		public Transform GetAnchor()
		{
			return null;
		}

		public void Activate(CameraSettings overrideCameraSettings)
		{
		}

		public void Deactivate()
		{
		}

		private void ClearRenderTexture(UnityEngine.RenderTexture renderTextureToClear)
		{
		}
	}
}
