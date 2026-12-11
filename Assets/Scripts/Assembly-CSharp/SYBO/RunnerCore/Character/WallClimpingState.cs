namespace SYBO.RunnerCore.Character
{
	public class WallClimpingState : MotorState
	{
		public float DistanceClimbed;

		public float DistanceAirClimbed;

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnBeforeMovement()
		{
		}

		public override void OnAfterMovement(ImpactFrameState impactState)
		{
		}
	}
}
