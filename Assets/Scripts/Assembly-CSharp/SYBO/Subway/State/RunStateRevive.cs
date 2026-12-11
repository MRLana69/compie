using SYBO.Common;

namespace SYBO.Subway.State
{
	public class RunStateRevive : BaseStateMachineState
	{
		private EventChannel _onReviveComplete;

		private MainCharacterSystem _mainCharacterSystem;

		private EnemySystem _enemySystem;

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

		public override void ExitState()
		{
		}
	}
}
