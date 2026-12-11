namespace SYBO.RunnerCore.Character
{
	public class DeterministicJumpingState : MotorState
	{
		private float _speed;

		private float _jumpT;

		private float _startY;

		private float _startZ;

		private float _jumpHeight;

		private float _apexTime;

		private float _gravity;

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnExit(MotorState nextState)
		{
		}

		public void SetupJump(float startZ, float startY, float jumpHeight, float speed)
		{
		}

		public override void OnBeforeMovement()
		{
		}

		public override void OnAfterMovement(ImpactFrameState impactState)
		{
		}

		private void HandleOnWorldReset(float amount)
		{
		}
	}
}
