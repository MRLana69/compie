using SYBO.Common.StateSystem;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States
{
	public class ReturnToCheckpointState : InGameState
	{
		private const float ReturnToCheckpointDelay = 0.5f;

		private const float ReturnToCheckpointDuration = 1f;

		private float _returnTime;

		private bool _startedMovingBack;

		private Vector3 _initialPosition;

		private Vector3 _targetPosition;

		public ReturnToCheckpointState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void OnUpdate()
		{
		}

		public override void Leave(State toState)
		{
		}
	}
}
