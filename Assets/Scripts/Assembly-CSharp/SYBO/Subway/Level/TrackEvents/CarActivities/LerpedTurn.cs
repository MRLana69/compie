using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents.CarActivities
{
	public class LerpedTurn : MonoBehaviour, ITurnable
	{
		protected MovingCarActivity _movingCarActivity;

		protected bool _turning;

		protected float _colliderPassProgress;

		private Transform _transform;

		private Collider _turnTrigger;

		private Transform _turnTarget;

		private Quaternion _turnStartRotation;

		private float _distanceStartToTarget;

		private Vector3 _vectStartToTarget;

		private Vector3 _dirToTarget;

		private Vector3 _turnStartPoint;

		private Vector3 _turnTargetDirectionForward;

		private Quaternion _turnTargetRotation;

		private Vector3 _turnHalfWayDirectionForward;

		private Vector3 _turnHalfWayDirectionUp;

		private Quaternion _turnHalfWayRotation;

		public void Init(MovingCarActivity movingCarActivity)
		{
		}

		public void Reset()
		{
		}

		public void StartTurning(Collider trigger)
		{
		}

		public virtual void Turn()
		{
		}
	}
}
