using UnityEngine;

namespace SYBO.Subway.Level
{
	public class BlockerObstacle : Obstacle
	{
		[SerializeField]
		private BlockerObstacleType _blockerTypes;

		[SerializeField]
		private bool _withCoins;

		[SerializeField]
		private bool _noLaneRailsUntilNextBlocker;
	}
}
