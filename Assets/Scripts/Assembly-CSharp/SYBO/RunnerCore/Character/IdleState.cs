namespace SYBO.RunnerCore.Character
{
	public class IdleState : MotorState
	{
		public IdleState(CharacterMotor motor)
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
