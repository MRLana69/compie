using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class TreadmillingState : MotorState
	{
		[SerializeField]
		private float _minDuration;

		private float _timer;

		public Vector3 TargetPosition { get; set; }

		public float ExitSpeed { get; set; }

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

		private void HandleOnWorldReset(float amount)
		{
		}

		public override bool ProcessInput(GestureInputType input)
		{
			return false;
		}
	}
}
