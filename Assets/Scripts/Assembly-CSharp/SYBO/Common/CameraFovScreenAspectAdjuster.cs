using UnityEngine;

namespace SYBO.Common
{
	public class CameraFovScreenAspectAdjuster : MonoBehaviour
	{
		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private float _maxAspect;

		[SerializeField]
		private float _maxFov;

		[SerializeField]
		private float _scalingAspect;

		[SerializeField]
		private float _scalingFov;

		private void OnEnable()
		{
		}

		private float ComputeFov()
		{
			return 0f;
		}

		private void OnValidate()
		{
		}

		public void RefreshFOV()
		{
		}

		private void RefreshScalingAspect()
		{
		}
	}
}
