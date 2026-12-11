namespace SYBO.RunnerCore.Character
{
	public class RollingState : MotorState
	{
		private float _rollElapsedTime;

		private bool _rollCancelled;

		private bool _rollCancelRequested;

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnExit(MotorState nextState)
		{
		}

		public override void OnBeforeMovement()
		{
		}

		public override void OnAfterMovement(ImpactFrameState impactState)
		{
		}

		public void CancelRoll()
		{
		}

		public override bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
