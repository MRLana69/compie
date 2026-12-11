using System.Collections;
using SYBO.Common.StateSystem;

namespace SYBO.Subway.StateSystem.States
{
	public class DeathState : State
	{
		private const float WaitTimeBeforeSkip = 0.5f;

		private const float WaitTimeBeforeScreen = 3f;

		private float _currentWaitTime;

		private bool _hasShownSaveMePopup;

		public DeathState(int id)
			: base(0)
		{
		}

		public override void Enter(State fromState)
		{
		}

		public override void OnUpdate()
		{
		}

		private void ReturnToTopMenu()
		{
		}

		private IEnumerator DelayGameOverScreen()
		{
			return null;
		}
	}
}
