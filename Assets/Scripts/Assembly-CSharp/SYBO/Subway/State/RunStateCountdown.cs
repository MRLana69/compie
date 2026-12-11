using SYBO.Common;

namespace SYBO.Subway.State
{
	public abstract class RunStateCountdown : BaseStateMachineState
	{
		private const float CountdownSpeed = 1.75f;

		private EventChannel _gameCountdownStartedEvent;

		private EventChannel _exitStateEvent;

		private IntVariable _pauseCountdown;

		private BoolVariable _runPaused;

		private BoolVariable _countdownActive;

		private int _countdownTime;

		private float _countdown;

		private float _lastCountdown;

		private bool _paused;

		private bool _skipFrame;

		protected override void SetupVariables()
		{
		}

		protected abstract EventChannel GetCountdownStartedEvent();

		protected abstract int GetCountdownTime();

		protected override void OnEnterState()
		{
		}

		protected override void OnStateUpdate()
		{
		}

		public override void ExitState()
		{
		}

		private void HandleApplicationPaused(bool onFocus)
		{
		}

		private void UnscaledCountdown()
		{
		}
	}
}
