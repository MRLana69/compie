using UnityEngine;

namespace SYBO.Subway.Level
{
	public class EnvironmentObstacle : Obstacle
	{
		[SerializeField]
		private EnvironmentObstacleType _obstacleType;

		[SerializeField]
		private TrackLane _blockedLanes;

		[SerializeField]
		private EnvironmentSegmentLength _obstacleLength;

		[SerializeField]
		[HideInInspector]
		private EnvironmentConstraint _environmentConstraint;

		public EnvironmentObstacleType ObstacleType => EnvironmentObstacleType.None;

		public TrackLane BlockedLanes => TrackLane.None;

		public EnvironmentSegmentLength ObstacleLength => (EnvironmentSegmentLength)0;

		public EnvironmentConstraint EnvironmentConstraint => default;

		private void OnValidate()
		{
		}
	}
}
