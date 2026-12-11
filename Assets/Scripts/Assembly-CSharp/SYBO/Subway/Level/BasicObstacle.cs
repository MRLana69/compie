using UnityEngine;

namespace SYBO.Subway.Level
{
	public class BasicObstacle : MonoBehaviour
	{
		[SerializeField]
		private BasicObstacleType _obstacleType;

		[SerializeField]
		private bool _withCoins;

		private void OnValidate()
		{
		}
	}
}
