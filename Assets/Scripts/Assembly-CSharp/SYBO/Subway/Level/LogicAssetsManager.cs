using System;
using System.Collections.Generic;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class LogicAssetsManager : SingletonMonoBehaviour<LogicAssetsManager>
	{
		[Serializable]
		public class BasicObstaclePrefab
		{
			[SerializeField]
			public BasicObstacleType Type;

			[SerializeField]
			public GameObject Prefab;

			internal BasicObstaclePrefab(BasicObstacleType type)
			{
			}
		}

		[Serializable]
		public class BlockerObstaclePrefab
		{
			[SerializeField]
			public BlockerObstacleType Type;

			[SerializeField]
			public GameObject Prefab;

			internal BlockerObstaclePrefab(BlockerObstacleType type)
			{
			}
		}

		[Serializable]
		public class EnvironmentObstaclePrefab
		{
			[SerializeField]
			public EnvironmentObstacleType Type;

			[SerializeField]
			public GameObject Prefab;

			internal EnvironmentObstaclePrefab(EnvironmentObstacleType type)
			{
			}
		}

		[Serializable]
		public class ObstacleAssets
		{
			[SerializeField]
			public List<BasicObstaclePrefab> basicObstacles;

			[SerializeField]
			public List<BasicObstaclePrefab> basicObstaclesWithCoins;

			[SerializeField]
			public List<BlockerObstaclePrefab> blockerObstacles;

			[SerializeField]
			public List<BlockerObstaclePrefab> blockerObstaclesWithCoins;

			[SerializeField]
			public List<EnvironmentObstaclePrefab> environmentObstacles;

			[SerializeField]
			public List<EnvironmentObstaclePrefab> environmentObstaclesExtended;

			internal ObstacleAssets()
			{
			}
		}

		[SerializeField]
		public ObstacleAssets obstacles;

		[SerializeField]
		public EnvironmentAssets environment;

		protected override void SubclassInitialize()
		{
		}

		public bool HasEnvironmentSegmentLogic(EnvironmentType envType)
		{
			return false;
		}

		public Transform SpawnEnvironmentSegmentLogic(EnvironmentType envType, EnvironmentSequence sequence)
		{
			return null;
		}

		public void DespawnEnvironmentSegmentLogic(Transform segmentTransform)
		{
		}
	}
}
