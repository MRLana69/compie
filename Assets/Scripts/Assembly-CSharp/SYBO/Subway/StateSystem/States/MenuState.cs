using SYBO.Common.StateSystem;
using SYBO.Subway.Characters;

namespace SYBO.Subway.StateSystem.States
{
	public class MenuState : State
	{
		private Game _game;

		private Character _character;

		private FollowingGuard _followingGuard;

		public MenuState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		private void SetMenuCamera()
		{
		}
	}
}
