using UnityEngine;

namespace SYBO.Subway.Pickups
{
	public class PickupRotate : MonoBehaviour
	{
		[SerializeField]
		private Transform _target;

		[SerializeField]
		private float _speed;

		[SerializeField]
		private float _rotatePhase;

		private float _worldPosZ;

		private Vector3 _localEuler;

		private bool _willRotate;

		public bool WillRotate => false;

		public void Awake()
		{
		}

		protected void OnDestroy()
		{
		}

		public void PhasedRotate(float time)
		{
		}

		private void Activate()
		{
		}

		private void StopRotating()
		{
		}

		private void PickupController_OnActivate()
		{
		}

		private void TrackObject_OnActivate()
		{
		}

		private void TrackObject_OnDeactivate()
		{
		}
	}
}
