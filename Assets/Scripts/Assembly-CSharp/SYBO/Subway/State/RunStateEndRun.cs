using SYBO.Common;

namespace SYBO.Subway.State
{
	public class RunStateEndRun : BaseStateMachineState
	{
		private EventChannel _gameEndedRunChannel;

		private BoolVariable _runPaused;

		private BoolVariable _isInPlayState;

		protected override void SetupVariables()
		{
		}

		protected override void OnEnterState()
		{
		}
	}
}
