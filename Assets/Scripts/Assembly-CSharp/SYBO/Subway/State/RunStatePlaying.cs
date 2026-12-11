using SYBO.Common;
using SYBO.RunnerCore.Powers;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway.State
{
	public class RunStatePlaying : BaseStateMachineState
	{
		private JetpackCoinSpawner _jetpackCoinSpawner;

		private EventChannel _runPlayStateEntered;

		private Vector3 _anchorPosition;

		private RunSessionData _runSessionData;

		private MissionTargetHelper _missionTargetHelper;

		private SpawnController _spawnController;

		private MainCharacterSystem _mainCharacterSystem;

		private EnemySystem _enemySystem;

		private RouteGenerationSystem _routeGenerationSystem;

		private RunDebugSystem _debugSystem;

		private TrainAudioSystem _trainAudioSystem;

		private BoosterSystem _boosterSystem;

		private PowerSystem _powerSystem;

		protected override void SetupVariables()
		{
		}

		protected override void OnInitSystems()
		{
		}

		protected override void OnEnterState()
		{
		}

		protected override void OnStateUpdate()
		{
		}
	}
}
