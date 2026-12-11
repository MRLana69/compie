namespace SYBO.RunnerCore.Character
{
	public class DivingState : MotorState
	{
		public float DiveElapsedTime;

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnBeforeMovement()
		{
		}

		public override void OnAfterMovement(ImpactFrameState impactState)
		{
		}

		public override bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
