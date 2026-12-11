using SYBO.Common;

namespace SYBO.Subway.State
{
	public class RunStateEnterRun : BaseStateMachineState
	{
		private SpawnController _spawnController;

		private BoolVariable _isInPlayState;

		private MainCharacterSystem _mainCharacterSystem;

		private EnemySystem _enemySystem;

		private RouteGenerationSystem _routeGenerationSystem;

		private HoverboardSystem _hoverboardSystem;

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

		public override void ExitState()
		{
		}
	}
}
