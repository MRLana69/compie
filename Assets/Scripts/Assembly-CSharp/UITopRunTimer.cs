using TopRun;
using UI.Generic.Layout;
using UI.Screens;
using UnityEngine;

public class UITopRunTimer : MonoBehaviour
{
	[SerializeField]
	private UILabel _currentTopRunWeek;

	[SerializeField]
	private UILabel _timerLabel;

	[SerializeField]
	private PauseScreen _pauseScreen;

	[SerializeField]
	private Layout _timerLayout;

	private bool _lessThanAdayLeft;

	private int _totalSeconds;

	private IManager _tournamentManager;

	private ITournament _currentTournament;

	public void DoTimer()
	{
	}

	private void SetTextTopRunTimerLabels()
	{
	}

	private void Update()
	{
	}
}
