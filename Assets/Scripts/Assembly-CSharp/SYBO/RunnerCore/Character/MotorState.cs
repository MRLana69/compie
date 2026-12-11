namespace SYBO.RunnerCore.Character
{
	public abstract class MotorState
	{
		public CharacterMotor Motor { get; protected set; }

		public virtual void OnEnter(MotorState prevState)
		{
		}

		public virtual void OnExit(MotorState nextState)
		{
		}

		public virtual void OnBeforeMovement()
		{
		}

		public virtual void OnCollision(ImpactFrameState impactFrame)
		{
		}

		public virtual void OnAfterMovement(ImpactFrameState impactState)
		{
		}

		public virtual bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
