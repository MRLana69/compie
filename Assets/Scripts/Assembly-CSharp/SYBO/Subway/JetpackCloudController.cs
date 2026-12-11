using UnityEngine;

namespace SYBO.Subway
{
	public class JetpackCloudController : MonoBehaviour
	{
		[SerializeField]
		private float _rotationOffset;

		[SerializeField]
		private float _rotationSpeed;

		[SerializeField]
		private float _rotationIntensity;

		[SerializeField]
		private float _rotationTime;

		private Transform _target;

		private Vector3 _baseRotation;

		private float _rotationVelocity;

		private float _localTime;

		private bool _attached;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}

		public void Attach(Transform target)
		{
		}

		public void Detach()
		{
		}
	}
}
