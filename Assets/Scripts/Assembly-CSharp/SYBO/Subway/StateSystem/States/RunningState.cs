using SYBO.Common.StateSystem;
using SYBO.Subway.Inputs;

namespace SYBO.Subway.StateSystem.States
{
	public class RunningState : InGameState
	{
		public RunningState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void OnUpdate()
		{
		}

		public override void HandleCriticalHit()
		{
		}

		public override void HandleSwipe(SwipeDir swipeDir)
		{
		}

		public override void HandleDoubleTap()
		{
		}

		private void LogEventForHoverboardStartAttempt(bool successful)
		{
		}
	}
}
