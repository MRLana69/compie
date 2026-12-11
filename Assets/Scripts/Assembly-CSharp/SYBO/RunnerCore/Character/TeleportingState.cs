using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class TeleportingState : MotorState
	{
		[SerializeField]
		private float _teleportDuration;

		[SerializeField]
		private CharacterMotorEvents _events;

		private Vector3 _velocityOnEntry;

		private Vector3 _entryPosition;

		private float _timer;

		private MotorState _prevState;

		public TeleportExitPad ExitPad { get; set; }

		public override void OnEnter(MotorState prevState)
		{
		}

		public override void OnExit(MotorState nextState)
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
