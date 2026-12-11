using SYBO.Common;

namespace SYBO.Subway.State
{
	public class RunStateMainMenu : BaseStateMachineState
	{
		private BoolVariable _runPaused;

		private ActivePowerups _activePowerups;

		private SpawnController _spawnController;

		private EnemySystem _enemySystem;

		private RouteGenerationSystem _routeGenerationSystem;

		private MainCharacterSystem _mainCharacterSystem;

		private ThemeSystem _themeSystem;

		private ReviveSystem _reviveSystem;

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
