using SYBO.Common.StateSystem;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States
{
	public class EnterPlayState : State
	{
		private const string EnterPlayAnimationName = "introRun";

		private const string EnterPlayCameraAnimationName = "startPan";

		private Camera _camera;

		private Animation _characterAnimation;

		private float _fovStart;

		public EnterPlayState(int id)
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
