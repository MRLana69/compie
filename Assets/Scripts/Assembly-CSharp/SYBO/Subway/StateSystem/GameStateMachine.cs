using SYBO.Common.StateSystem;
using SYBO.Subway.Inputs;

namespace SYBO.Subway.StateSystem
{
	public class GameStateMachine : StateMachine
	{
		private static GameStateMachine _instance;

		public const int MenuStateId = 0;

		public const int EnterPlayStateId = 1;

		public const int RunningStateId = 2;

		public const int HeadstartStateId = 3;

		public const int JetpackStateId = 4;

		public const int PogostickStateId = 5;

		public const int ReturnToCheckpointStateId = 6;

		public const int DieWhenGroundedStateId = 7;

		public const int DeathStateId = 8;

		public const int MenuTriggerId = 100;

		public const int EnterPlayTriggerId = 101;

		public const int RunningTriggerId = 102;

		public const int HeadstartTriggerId = 103;

		public const int JetpackTriggerId = 104;

		public const int PogostickTriggerId = 105;

		public const int ReturnToCheckpointTriggerId = 106;

		public const int DieWhenGroundedTriggerId = 107;

		public const int DeathTriggerId = 108;

		public static GameStateMachine Instance => null;

		private GameStateMachine(IScheduler scheduler)
			: base(null)
		{
		}

		public static void Initialize()
		{
		}

		public static void GenerateStateMachine()
		{
		}

		public bool IsInGame()
		{
			return false;
		}

		public void HandleSwipe(SwipeDir swipeDir)
		{
		}

		public void HandleDoubleTap()
		{
		}

		public void HandleCriticalHit()
		{
		}
	}
}
