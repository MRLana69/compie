using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class JetpackPowerEffect : TimeTrackedPowerEffect
	{
		[SerializeField]
		private JetpackCoinSpawner _coinSpawner;

		[SerializeField]
		private EventDespawner _eventDespawnerPrefab;

		[SerializeField]
		private LaneChangeAbility _flyingLaneChanging;

		[SerializeField]
		private float _targetHeight;

		[SerializeField]
		private float _flightSpeedMultiplier;

		[SerializeField]
		private float _heightAdjustmentTime;

		[SerializeField]
		private float _coinZStartOffset;

		[SerializeField]
		private EventChannelFloat _scheduleLandingEvent;

		[SerializeField]
		private EventChannelFloat _landingPlacedEvent;

		private LaneChangeAbilityInstance _laneChangeAbilityInstance;

		private EventDespawner _despawner;

		private MainCharacterSystem _characterSystem;

		private RouteGenerationSystem _routeGenerationSystem;

		private CharacterMotor CharacterMotor => null;

		private float FlightSpeed => 0f;

		private void Awake()
		{
		}

		public override void OnActivated()
		{
		}

		public override void OnDeactivated()
		{
		}

		private void OnLandingPlaced(float position)
		{
		}
	}
}
