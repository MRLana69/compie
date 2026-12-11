using UnityEngine;

namespace SYBO.Common
{
	public class MainCameraController : MonoBehaviour
	{
		[SerializeField]
		private float _shakeStrength;

		[SerializeField]
		private float _shakeDuration;

		private Vector3 _shake;

		public Transform CurrentTransformTarget;

		private void LateUpdate()
		{
		}

		public void Shake()
		{
		}
	}
}
