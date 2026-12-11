using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public class MovingObjectTrackEvent : TrackEvent, IMoveObjectActivityInitializer, IActivityInitializer
	{
		[SerializeField]
		private MovingObjectActivity _activityPrefab;

		private Transform _activityPrefabTransform;

		[SerializeField]
		private float _speed;

		[SerializeField]
		private bool _randomize;

		[SerializeField]
		private float _speedMax;

		private RouteChunk _routeChunk;

		Transform IMoveObjectActivityInitializer.Transform => null;

		public RouteChunk RouteChunk => null;

		public float Speed => 0f;

		protected override void Initialize()
		{
		}

		protected override void Launch()
		{
		}
	}
}
