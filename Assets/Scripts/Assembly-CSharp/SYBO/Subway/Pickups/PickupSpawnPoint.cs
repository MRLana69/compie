using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Pickups.Pickers;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Pickups
{
	public class PickupSpawnPoint : MonoBehaviour
	{
		public const string PickupSpawnPointPrefabProjectPath = "Assets/Resources/Prefabs/Pickups/Refactored/PickupSpawnPoint.prefab";

		[SerializeField]
		internal GameObject _pickupParent;

		[SerializeField]
		internal SpawnPointMode __spawnPointMode;

		[SerializeField]
		internal PickupType __forceSpawnPickupType;

		[SerializeField]
		internal SpawnPointDifficulty _spawnPointDifficulty;

		[SerializeField]
		internal SpawnPointHeight _spawnPointHeight;

		private PickupRotate _pickupRotate;

		private bool _ignoreJetpackZ;

		private PickupData _pickupData;

		internal bool __willIgnoreZPositionBeforeSpawn;

		private SpawnPointMode _spawnPointModeOriginal;

		private bool _willIgnoreZPositionBeforeSpawnOriginal;

		private PickupType _forceSpawnPickupTypeOriginal;

		private SpawnPointState __spawnPointState;

		private SpawnPointDifficulty _spawnPointDifficultyOriginal;

		private SpawnPointHeight _spawnPointHeightOriginal;

		private GameObject _spawnedPickupVisuals;

		private Collider _trigger;

		private TrackObject _trackObject;

		private List<TrackObject> _visualsTrackObjects;

		[CompilerGenerated]
		private Action<PickupSpawnPoint> m_OnRegistered;

		[CompilerGenerated]
		private Action<PickupSpawnPoint> m_OnDeregistered;

		[CompilerGenerated]
		private Action<PickupSpawnPoint> m_OnPickupDespawned;

		[CompilerGenerated]
		private Action<PickupSpawnPoint> m_OnPickupCollected;

		[CompilerGenerated]
		private Action<PickupSpawnPoint, PickerData> m_OnPickupSpawned;

		public SpawnPointMode SpawnPointMode
		{
			get
			{
				return SpawnPointMode.Normal;
			}
			internal set
			{
			}
		}

		public bool WillIgnoreZPositionBeforeSpawn
		{
			get
			{
				return false;
			}
			internal set
			{
			}
		}

		public PickupType ForceSpawnPickupType
		{
			get
			{
				return (PickupType)0;
			}
			internal set
			{
			}
		}

		public SpawnPointState SpawnPointState
		{
			get
			{
				return SpawnPointState.UnspawnedAndAvailable;
			}
			private set
			{
			}
		}

		public SpawnPointDifficulty SpawnPointDifficulty => (SpawnPointDifficulty)0;

		public SpawnPointHeight SpawnPointHeight => (SpawnPointHeight)0;

		public bool CanTriggerCollisionWithCharacter => false;

		public Route ContainingRoute { get; private set; }

		public PickupData PickupData => null;

		private bool IsAvailableAsTrackObject => false;

		public GameObject SpawnedPickupIcon => null;

		private bool IsPositionAcceptableBeforeSpawn => false;

		protected bool IsZPositionToGameStartAcceptableBeforeSpawn => false;

		protected bool IsZAvailableToJetpackState => false;

		public event Action<PickupSpawnPoint> OnRegistered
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

		public event Action<PickupSpawnPoint> OnDeregistered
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

		public event Action<PickupSpawnPoint> OnPickupDespawned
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

		public event Action<PickupSpawnPoint> OnPickupCollected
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

		public event Action<PickupSpawnPoint, PickerData> OnPickupSpawned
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

		protected void Awake()
		{
		}

		private void InitializeAllValues()
		{
		}

		private void SetForceSpawnPickupTypeAndOriginalTo(PickupType pickupType, bool ignoreJetpackZ)
		{
		}

		private void SetSpawnPointModeAndOriginalTo(SpawnPointMode spawnPointMode)
		{
		}

		private void SetWillIgnoreZPositionBeforeSpawnAndOriginalTo(bool willIgnoreZPositionBeforeSpawn)
		{
		}

		public void SetContainingRoute()
		{
		}

		public bool IsAvailableForSpawning(bool willShowDebugLog = false)
		{
			return false;
		}

		private bool IsStateAvailableForSpawning(bool willShowDebugLog = false)
		{
			return false;
		}

		private bool IsDistanceToCharacterAcceptableBeforeSpawn(bool willShowDebugLog = false)
		{
			return false;
		}

		private void Update()
		{
		}

		public void SetSpawnPointForced(PickupType pickupType, SpawnPointDifficulty spawnPointDifficulty, bool willOffsetYPosition, bool willIgnoreZPositionBeforeSpawn, bool willIgnoreJetpackZ)
		{
		}

		public void Register()
		{
		}

		public void Deregister()
		{
		}

		public void SpawnPickup(PickupData pickupData, PickerData pickerData)
		{
		}

		private void SpawnExistingPlaceholders()
		{
		}

		private void DeactivateAndDespawnChild()
		{
		}

		private void DeactivateChild()
		{
		}

		private void DespawnChild()
		{
		}

		public void MarkAsUnavailable()
		{
		}

		private void DebugLog(string message)
		{
		}

		private void TrackObject_OnActivate()
		{
		}

		private void TrackObject_OnDeactivate()
		{
		}

		public void TriggerCollisionWithCharacter(CharacterPickupParticles characterPickupParticles)
		{
		}
	}
}
