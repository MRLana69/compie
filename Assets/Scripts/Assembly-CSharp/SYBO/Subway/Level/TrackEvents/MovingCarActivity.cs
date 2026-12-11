using SYBO.Common;
using SYBO.Subway.Level.TrackEvents.CarActivities;
using SYBO.Subway.Placeholders.Lifecycles;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public class MovingCarActivity : Activity
	{
		[SerializeField]
		private PlaceholderLifecycle _carPlaceholderLifecycle;

		[SerializeField]
		private CollisionNotifier _brakingTrigger;

		private ITurnable _turnableBehaviour;

		private float _speed;

		private float _desiredSpeed;

		private float _brakeStartSpeed;

		private float _brakeStartDistance;

		private bool _braking;

		private bool _carAheadMoveOpposite;

		private MovingCarActivity _carAhead;

		private Transform _carAheadTransforn;

		private BoxCollider _collider;

		private RouteChunk _routeChunk;

		public float Speed => 0f;

		public float Acceleration { get; set; }

		protected override void Initialize()
		{
		}

		public override void Prepare(IActivityInitializer initializer)
		{
		}

		protected override void Execute()
		{
		}

		private void UpdateCurrentChunk()
		{
		}

		private void OnTriggerEnter(Collider trigger)
		{
		}

		public override void Stop()
		{
		}

		private void Brake()
		{
		}

		private Vector3 GapStartPoint()
		{
			return default;
		}

		private Vector3 GapEndPoint()
		{
			return default;
		}

		private void RouteChunk_OnDeactivate()
		{
		}

		private void BrakingTrigger_OnEnter(Collider otherCollider)
		{
		}

		private void BrakingTrigger_OnExit(Collider otherCollider)
		{
		}
	}
}
