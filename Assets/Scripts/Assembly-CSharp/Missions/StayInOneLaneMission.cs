using System.Collections;
using SYBO.Subway.Characters;

namespace Missions
{
	public class StayInOneLaneMission
	{
		private const int PROGRESS_INCREMENTS = 1;

		private bool _hasInited;

		private Character _character;

		private IEnumerator _countProgressCoroutine;

		private bool _coroutineIsRunning;

		private int _currentProgress;

		private static StayInOneLaneMission _instance;

		public static StayInOneLaneMission instance => null;

		public void Init()
		{
		}

		private void OnRunStarted()
		{
		}

		private void OnRunEnded(bool playerWasAutoRevived)
		{
		}

		private void OnRevived()
		{
		}

		private void OnMenuScreenShown()
		{
		}

		private void OnTrackChanged(Character.OnChangeTrackDirection direction)
		{
		}

		private void OnMissionSetCompleted()
		{
		}

		private void StartCountingProgressIfNeeded()
		{
		}

		private IEnumerator CountMissionProgressCoroutine(int goal)
		{
			return null;
		}

		private bool IsMissionActive(MissionType missionType, out int goal)
		{
			goal = default;
			return false;
		}
	}
}
