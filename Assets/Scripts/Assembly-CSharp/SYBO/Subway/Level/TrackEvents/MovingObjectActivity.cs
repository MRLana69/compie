using SYBO.Subway.Placeholders.Lifecycles;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public class MovingObjectActivity : Activity
	{
		[SerializeField]
		private PlaceholderLifecycle _movingObject;

		private float _speed;

		private float _desiredSpeed;

		private Transform _initialParent;

		private RouteChunk _routeChunk;

		public float Speed => 0f;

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

		public override void Stop()
		{
		}

		private void RouteChunk_OnDeactivate()
		{
		}
	}
}
