using System;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class BoosterSystem : ScriptableObjectSystem
	{
		private const int MaxBoosterTier = 3;

		[SerializeField]
		private ActivePowerups _activePowerups;

		[SerializeField]
		private float _boosterViewWindow;

		[SerializeField]
		private EventChannel _activateHeadstartEvent;

		[SerializeField]
		private EventChannel _headstartEngagedEvent;

		[SerializeField]
		private EventChannel _headstartIncreasedEvent;

		[SerializeField]
		private EventChannel _headstartEndedEvent;

		[SerializeField]
		private EventChannelFloat _scheduleLandingEvent;

		[SerializeField]
		private EventChannelFloat _landingPlacedEvent;

		[SerializeField]
		private EventChannel _playerQuitRunEvent;

		[SerializeField]
		private EventChannel _speedChangeEventChannel;

		[SerializeField]
		private float _heightAdjustTime;

		[SerializeField]
		private HeadstartTier[] _headstartTiers;

		[SerializeField]
		private FloatVariable _currentHeadstartDuration;

		[SerializeField]
		private SpawnID[] _spawnIds;

		[SerializeField]
		private EventDespawner _despawnerPrefab;

		[SerializeField]
		private EventChannel _activateScoreBoosterEvent;

		[SerializeField]
		private EventChannel _scoreBoosterAddedEvent;

		[SerializeField]
		private List<int> _boosterTierMultiplier;

		private float _headstartTime;

		private float _startZ;

		[NonSerialized]
		private List<Transform> _spawnedPowerups;

		private EventDespawner _despawner;

		private FlyingState _flyingState;

		private MainCharacterSystem _mainCharacterSystem;

		private RouteGenerationSystem _routeGenerationSystem;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		private SpawnController _spawnController;

		public float HeadstartViewTimer { get; private set; }

		public float ScoreBoosterViewTimer { get; private set; }

		public bool HeadstartActive => false;

		public bool ScoreBoosterActive => false;

		public bool HeadstartMaxed => false;

		public bool ScoreBoosterMaxed => false;

		private CharacterMotor CharacterMotor => null;

		private CharacterStumble CharacterStumble => null;

		private HeadstartTier CurrentHeadstartConfig => null;

		private int HeadstartTier
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int ScoreBoosterTier
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		private void ResetBoosters()
		{
		}

		public void StartHeadstartTimer()
		{
		}

		private void HandleOnActivateHeadstart()
		{
		}

		public void TryToUseHeadstart()
		{
		}

		private void UseHeadstart()
		{
		}

		private void StartFlight()
		{
		}

		private void UpdateFlight()
		{
		}

		private void HandleOnLandingPlaced(float position)
		{
		}

		public void FinishFlightIfNeeded()
		{
		}

		private void HandleFlightFinished()
		{
		}

		private void SpawnPowerups()
		{
		}

		private void SpawnPowerup(int lane, SpawnID spawnID)
		{
		}

		private void AdjustPowerupPositions(float position)
		{
		}

		private void HandleOnPlayerQuitRun()
		{
		}

		public void StartScoreBoosterTimer()
		{
		}

		private void HandleOnActivateScoreBooster()
		{
		}

		public void TryToUseScoreBooster()
		{
		}

		private void UseScoreBooster()
		{
		}

		public void WorldReposition(float amount)
		{
		}

		public void UpdateBoosterSystem()
		{
		}

		public void HideHeadstart()
		{
		}

		private bool CanUseBooster(CurrencyType boosterType)
		{
			return false;
		}

		private void HandleWorldReset(float amount)
		{
		}
	}
}
