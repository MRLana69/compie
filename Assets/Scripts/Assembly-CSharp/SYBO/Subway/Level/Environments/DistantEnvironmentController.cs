using System;
using System.Collections.Generic;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Subway.Level.Environments
{
	public class DistantEnvironmentController : SingletonMonoBehaviour<DistantEnvironmentController>
	{
		public enum EnvironmentSide
		{
			Left = 0,
			Right = 1,
			Both = 2
		}

		[Serializable]
		public class DistantObjectGlobalConfig
		{
			[SerializeField]
			private float _globalMinDistanceFirstSpawn;

			[SerializeField]
			private float _globalMinDistanceBetween;

			public float GlobalMinDistanceFirstSpawn => 0f;

			public float GlobalMinDistanceBetween => 0f;
		}

		[Serializable]
		public class DistantObjectConfig
		{
			[SerializeField]
			private string _name;

			[SerializeField]
			private Transform[] _prefabs;

			[SerializeField]
			private EnvironmentSide _environmentSide;

			[SerializeField]
			private EnvironmentKind[] _environmentKind;

			[SerializeField]
			private float _projectionSourceOffsetXMin;

			[SerializeField]
			private float _projectionSourceOffsetXMax;

			[SerializeField]
			private float _minDistanceFirstSpawn;

			[SerializeField]
			private float _minDistanceBetween;

			[SerializeField]
			private float _spawnProbability;

			public string Name => null;

			public Transform[] Prefabs => null;

			public EnvironmentSide EnvironmentSide => EnvironmentSide.Left;

			public EnvironmentKind[] EnvironmentKind => null;

			public float ProjectionSourceOffsetXMin => 0f;

			public float ProjectionSourceOffsetXMax => 0f;

			public float MinDistanceFirstSpawn => 0f;

			public float MinDistanceBetween => 0f;

			public float SpawnProbability => 0f;

			public Transform GetRandomPrefab()
			{
				return null;
			}
		}

		private class DistantObjectSpawner
		{
			private List<Transform> _spawnedTransforms;

			private float _lastSpawnGamePositionZ;

			public DistantObjectConfig Config { get; private set; }

			public DistantObjectSpawner(DistantObjectConfig config)
			{
			}

			public void Reset()
			{
			}

			public bool CanSpawnAt(float gamePositionZ, EnvironmentKind environmentKind)
			{
				return false;
			}

			private bool CanSpawnAtEnvironmentKind(EnvironmentKind environmentKind)
			{
				return false;
			}

			public void Spawn(float spawnGamePositionZ, Vector3 cameraGamePosition, Transform parent)
			{
			}

			public void CheckForDespawn(float cameraGamePositionZ)
			{
			}

			public bool HasSpawned(Transform instance)
			{
				return false;
			}
		}

		private const float SpawnDistance = 1260f;

		private const float SpawnCheckDistance = 90f;

		private const float DistantObjectDespawnDistance = -90f;

		private const float MinimumXOffset = 250f;

		private const float MaximumXOffset = 1500f;

		private const float MaximumProjectedX = 500f;

		private bool _distantEnvironmentActive;

		private DistantObjectGlobalConfig _distantObjectGlobalConfig;

		private DistantObjectSpawner[] _distantObjectSpawners;

		private float _lastCharacterGamePositionZ;

		private float _distanceSinceLastSpawnCheck;

		private float _lastSpawnGamePositionZ;

		private List<DistantObject> _activeDistantObjects;

		private List<DistantObjectSpawner> _spawnableSpawners;

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}

		private void Game_OnMenuScreenShown()
		{
		}

		private void UpdateDistantEnvironment(float characterDeltaZ, Vector3 cameraGamePosition)
		{
		}

		public int GetObjectSettingIndex(Transform instance)
		{
			return 0;
		}

		public void RegisterDistantObject(DistantObject obj)
		{
		}

		public void DeregisterDistantObject(DistantObject obj)
		{
		}
	}
}
