namespace SYBO.RunnerCore.Character
{
	public class JumpingState : MotorState
	{
		private bool _didLeaveGround;

		public override void OnBeforeMovement()
		{
		}

		public override void OnAfterMovement(ImpactFrameState impactState)
		{
		}
	}
}
