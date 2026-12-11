namespace SYBO.RunnerCore.Character
{
	public class DeathState : MotorState
	{
		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnBeforeMovement()
		{
		}

		public override bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
