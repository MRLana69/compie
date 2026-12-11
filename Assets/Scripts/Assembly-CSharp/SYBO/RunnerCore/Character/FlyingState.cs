namespace SYBO.RunnerCore.Character
{
	public class FlyingState : MotorState
	{
		private float _startZ;

		private float _startY;

		private float _flightDistance;

		private float _flightSpeed;

		private float _heightAdjustTime;

		private float _heightTimer;

		public float TargetHeight { get; private set; }

		public float HeightDelta => 0f;

		public float FlightDelta => 0f;

		public void SetupFlight(float startZ, float startY, float targetHeight, float duration, float flightSpeed, float heightAdjustTime)
		{
		}

		public void ExtendFlight(float targetHeight, float duration, float flightSpeed)
		{
		}

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnExit(MotorState nextState)
		{
		}

		private void FinishFlight()
		{
		}

		public override void OnBeforeMovement()
		{
		}

		private void HandleOnWorldReset(float amount)
		{
		}

		public override bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
