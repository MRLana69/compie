namespace SYBO.RunnerCore.Character
{
	public class CustomJumpingState : MotorState
	{
		private CustomJumpSettings _settings;

		private float _jumpTime;

		private float _totalJumpTime;

		private float _startY;

		private float _startZ;

		private float _cappedY;

		private bool _isFalling;

		public float JumpT { get; private set; }

		public void SetupJump(float startZ, float startY, CustomJumpSettings settings)
		{
		}

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnExit(MotorState nextState)
		{
		}

		private void HandleOnWorldReset(float amount)
		{
		}

		public override void OnBeforeMovement()
		{
		}

		public override void OnAfterMovement(ImpactFrameState impactState)
		{
		}

		public override void OnCollision(ImpactFrameState impactFrame)
		{
		}

		public override bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
