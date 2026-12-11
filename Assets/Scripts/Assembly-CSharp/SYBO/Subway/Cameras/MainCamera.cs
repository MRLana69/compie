using UnityEngine;

namespace SYBO.Subway.Cameras
{
	public class MainCamera : MonoBehaviour
	{
		[SerializeField]
		private Transform _skyPlaneTransform;

		[SerializeField]
		private Transform _reviveEffectTransform;

		[SerializeField]
		private Transform _speedStripesTransform;

		private Camera _camera;

		public Transform SkyPlane => null;

		public Transform ReviveEffectTransform => null;

		protected void Awake()
		{
		}
	}
}
