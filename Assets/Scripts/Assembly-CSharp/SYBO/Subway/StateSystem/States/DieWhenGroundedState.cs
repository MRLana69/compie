using SYBO.Common.StateSystem;
using SYBO.Subway.Characters;

namespace SYBO.Subway.StateSystem.States
{
	public class DieWhenGroundedState : State
	{
		private Character _character;

		private int _frameCount;

		public DieWhenGroundedState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void OnUpdate()
		{
		}
	}
}
