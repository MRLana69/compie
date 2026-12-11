using System;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	[Serializable]
	public class PickupData : ICloneable
	{
		[SerializeField]
		private PickupType _pickupType;

		[SerializeField]
		private GameObject _pickupVisualsPrefab;

		[SerializeField]
		private PickupEnabledState _pickupEnabledState;

		[SerializeField]
		private SpawnPointDifficulty _spawnPointDifficulty;

		[SerializeField]
		private SpawnPointHeight _spawnPointHeight;

		[SerializeField]
		private SpawnDistanceMinToPreviousMode _spawnDistanceMinToPreviousMode;

		[SerializeField]
		private float _spawnDistanceMinToPrevious;

		[SerializeField]
		private float _spawnWeight;

		public PickupType PickupType => (PickupType)0;

		public GameObject PickupVisualsPrefab => null;

		public PickupEnabledState PickupEnabledState
		{
			get
			{
				return PickupEnabledState.Enabled;
			}
			set
			{
			}
		}

		public SpawnPointDifficulty SpawnPointDifficulty => (SpawnPointDifficulty)0;

		public SpawnPointHeight SpawnPointHeight => (SpawnPointHeight)0;

		public SpawnDistanceMinToPreviousMode SpawnDistanceMinToPreviousMode
		{
			get
			{
				return SpawnDistanceMinToPreviousMode.ResetAtRunStart;
			}
			set
			{
			}
		}

		public float SpawnDistanceMinToPrevious => 0f;

		public float SpawnWeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public PickupData()
		{
		}

		public PickupData(PickupType pickupType, GameObject pickupVisualsPrefab, PickupEnabledState pickupEnabledState, SpawnPointHeight spawnPointHeight, SpawnPointDifficulty spawnPointDifficulty, SpawnDistanceMinToPreviousMode spawnDistanceMinToPreviousMode, float spawnDistanceMinToPrevious)
		{
		}

		public PickupData(PickupData other)
		{
		}

		public object Clone()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public bool IsCompatibleWithSpawnPoint(PickupSpawnPoint pickupSpawnPoint)
		{
			return false;
		}

		private bool IsCompatibleWithSpawnPointDifficulty(PickupSpawnPoint pickupSpawnPoint)
		{
			return false;
		}

		private bool IsCompatibleWithSpawnPointHeight(PickupSpawnPoint pickupSpawnPoint)
		{
			return false;
		}

		private bool IsCompatibleWithSpawnPointZPosition(PickupSpawnPoint pickupSpawnPoint)
		{
			return false;
		}

		private bool IsCompatibleWithConstrainingBuilder(PickupSpawnPoint pickupSpawnPoint)
		{
			return false;
		}

		private void DebugLog(string message)
		{
		}
	}
}
