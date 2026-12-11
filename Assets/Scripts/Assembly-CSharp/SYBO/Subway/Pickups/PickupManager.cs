using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Components.Utilities;
using SYBO.Subway.Pickups.Pickers;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	public class PickupManager : SingletonMonoBehaviour<PickupManager>
	{
		private enum ReasonToResetHistory
		{
			SESSION_STARTED = 0,
			GAME_STARTED = 1,
			RUN_STARTED = 2
		}

		public class PickupEventArgs : EventArgs
		{
			public readonly PickupSpawnPoint SpawnPoint;

			public readonly PickupData PickupData;

			public readonly SpawnPointMode SpawnPointMode;

			public PickupEventArgs(PickupSpawnPoint spawnPoint, PickupData pickupData, SpawnPointMode spawnPointMode)
			{
			}
		}

		private const int PickerTypeShortNameLength = 8;

		private const int PickupTypeShortNameLength = 9;

		private const int DelayBeforeUpdatingPickerCollectionCountMax = 60;

		public static readonly float SpawnDistanceMinToCharacter;

		[SerializeField]
		private bool _willDebugLogPickers;

		[SerializeField]
		private bool _willDebugLogPickupData;

		[SerializeField]
		internal GameObject _pickupSpawnPointPrefab;

		[SerializeField]
		private float _spawnDistanceMinToGameStart;

		[SerializeField]
		internal PickupData[] _pickupData;

		[SerializeField]
		public PickerData[] _pickerData;

		private List<PickupSpawnPoint> _pickupSpawnPoints;

		internal PickerCollection _pickerCollection;

		private int _delayBeforeUpdatingPickerCollectionCount;

		public readonly Dictionary<int, float> PickupLastSpawnZGamePosition;

		public readonly Dictionary<int, float> PickerLastSpawnZGamePosition;

		[CompilerGenerated]
		private EventHandler<PickupEventArgs> m_OnPickupSpawned;

		[CompilerGenerated]
		private EventHandler<PickupEventArgs> m_OnPickupDespawned;

		[CompilerGenerated]
		private EventHandler<PickupEventArgs> m_OnPickupCollected;

		[CompilerGenerated]
		private Action<PickupSpawnPoint> m_OnPickupSpawnPointRegistered;

		[CompilerGenerated]
		private Action<PickupSpawnPoint> m_OnPickupSpawnPointDeregistered;

		[CompilerGenerated]
		private Action<PickerRemovedEventArgs> m_OnPickerRemoved;

		public float SpawnDistanceMinToGameStart => 0f;

		internal List<PickupSpawnPoint> PickupSpawnPointList => null;

		public bool WillDebugLogPickers => false;

		public bool WillDebugLogPickupData => false;

		public event EventHandler<PickupEventArgs> OnPickupSpawned
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event EventHandler<PickupEventArgs> OnPickupDespawned
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event EventHandler<PickupEventArgs> OnPickupCollected
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PickupSpawnPoint> OnPickupSpawnPointRegistered
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PickupSpawnPoint> OnPickupSpawnPointDeregistered
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<PickerRemovedEventArgs> OnPickerRemoved
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected override void SubclassInitialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected void FixedUpdate()
		{
		}

		public PickupData GetPickupDataForPickupType(PickupType pickupType)
		{
			return null;
		}

		public bool HasPickupDataForPickupType(PickupType pickupType)
		{
			return false;
		}

		internal PickerData GetPickerDataForPickerType(PickerType pickerType)
		{
			return null;
		}

		private void UpdatePickerCollection(bool isForcedUpdate)
		{
		}

		public void UpdatePickerCollectionForced()
		{
		}

		public void SetPickerState(PickerType pickerType, PickerEnabledState state)
		{
		}

		public void RegisterPickupSpawnPoint(PickupSpawnPoint pickupSpawnPoint)
		{
		}

		public void DeregisterPickupSpawnPoint(PickupSpawnPoint pickupSpawnPoint)
		{
		}

		public GameObject SpawnPickupSpawnPoint()
		{
			return null;
		}

		public void Despawn(Transform transformToDespawn)
		{
		}

		public bool IsSpawned(Transform transformToDespawn)
		{
			return false;
		}

		public GameObject Spawn(Transform transformToSpawn, Vector3 position, Quaternion rotation)
		{
			return null;
		}

		private void ResetPickupAndPickerLastPositions(ReasonToResetHistory reasonToResetHistory)
		{
		}

		private void ResetPickupLastSpawnPositions(ReasonToResetHistory reasonToResetHistory)
		{
		}

		private void ResetPickerLastSpawnPositions(ReasonToResetHistory reasonToResetHistory)
		{
		}

		public void Game_OnGameStarted()
		{
		}

		public void Game_OnRunStarted(bool wasPlayerRevived, bool revivedWithAds = false, bool adsWasAvailable = true, bool adsFailed = false)
		{
		}

		private void PickerCollection_OnPickerRemoveRequest(PickerRemoveRequestEventArgs pickerRemoveRequestEvent)
		{
		}

		private void PickupSpawnPoint_OnPickupSpawned(PickupSpawnPoint pickupSpawnPoint, PickerData pickerData)
		{
		}

		private void PickupSpawnPoint_OnPickupCollected(PickupSpawnPoint pickupSpawnPoint)
		{
		}

		private void PickupSpawnPoint_OnPickupDespawned(PickupSpawnPoint pickupSpawnPoint)
		{
		}

		private void PickupSpawnPoint_OnRegistered(PickupSpawnPoint pickupSpawnPoint)
		{
		}

		private void PickupSpawnPoint_OnDeregistered(PickupSpawnPoint pickupSpawnPoint)
		{
		}

		private static int SortSpawnPointsClosestFirst(PickupSpawnPoint left, PickupSpawnPoint right)
		{
			return 0;
		}
	}
}
