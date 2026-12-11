using System.Collections.Generic;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public class MovingCarTrackEvent : CharacterTriggeredTrackEvent, IMoveObjectActivityInitializer, IActivityInitializer
	{
		[SerializeField]
		private MovingCarActivity _activityPrefab;

		private Transform _activityPrefabTransform;

		[SerializeField]
		private float _speed;

		[SerializeField]
		private bool _randomize;

		[SerializeField]
		private AnimationCurve spawnProbability;

		[SerializeField]
		private float _speedMax;

		private List<Collider> _collidersInSpawnArea;

		Transform IMoveObjectActivityInitializer.Transform => null;

		public RouteChunk RouteChunk { get; private set; }

		public float Speed => 0f;

		protected override void Initialize()
		{
		}

		private void OnTriggerEnter(Collider otherCollider)
		{
		}

		private void OnTriggerExit(Collider otherCollider)
		{
		}

		protected override void Launch()
		{
		}

		protected override void TrackObject_OnActivate()
		{
		}

		private bool ShouldSpawn()
		{
			return false;
		}
	}
}
