using System;
using UnityEngine;

namespace TopRun.UI
{
	public class TopRunNormalStateHelper : MonoBehaviour
	{
		private enum NormalStateType
		{
			Ongoing = 0,
			WaitingForResults = 1,
			Over = 2
		}

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UILabel _leftLabel;

		[SerializeField]
		private UILabel _rightLabel;

		private ITournament _currentTournament;

		private const string ZERO_CLOCK = "00:00:00";

		private const int HOURS_THRESHOLD = 100;

		private const string DAYS_LEFT_FORMAT = "[B6CCE0]{0}[-] {1}";

		private NormalStateType currentState { get; set; }

		public void InitNormalState()
		{
		}

		private void Update()
		{
		}

		private void SetOngoingState(ITournament tournament)
		{
		}

		private void SetWaitingForResultsState(ITournament tournament)
		{
		}

		private void SetOverState(ITournament tournament)
		{
		}

		private string GetDaysLeft(DateTime tournamentEnd)
		{
			return null;
		}

		private static string GetDaysPostfix(DateTime tournamentEnd)
		{
			return null;
		}

		private bool HasNextTournamentStarted(DateTime nextTournamentStartTime)
		{
			return false;
		}

		private string GetTimeToNextTournament(DateTime nextTournamentStartTime)
		{
			return null;
		}

		private string GetTimeLeftFormatted(TimeSpan timeSpan)
		{
			return null;
		}
	}
}
