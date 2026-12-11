using System.Collections.Generic;
using TopRun;
using UnityEngine;

public class FriendGhostHandler : MonoBehaviour
{
	private IManager _tournamentManager;

	public FriendGhostHelper helper;

	public Texture dummyImage;

	private Challenger[] challengersDescending;

	private Challenger currentChallenger;

	private List<IPlayer> topRunPlayers;

	private bool _localUserHighscoreInserted;

	private bool _localUserTopRunInserted;

	private bool _insertedAnyUser;

	private bool _passedLocalHighScore;

	private bool _passedLocalTopRunScore;

	private bool _gameRunning;

	private int _currentThreshold;

	private int _currentChallengerIndex;

	private int _localHighestScore;

	private int _localTopRunScore;

	private int _numberOfCharactersInScore;

	private Color localPlayerColor;

	private Color friendColor;

	private Color topRunHighscoreTitleColor;

	private Color normalHighScoreTitleColor;

	private void Init()
	{
	}

	private void OnDestroy()
	{
	}

	private void Awake()
	{
	}

	public void NewGame()
	{
	}

	private bool IsTopRunTournamentRunning()
	{
		return false;
	}

	private void RefreshListOnSettingsChanged(bool settingValue)
	{
	}

	private Challenger[] GetFriends()
	{
		return null;
	}

	private Challenger[] GetTopRunPlayers()
	{
		return null;
	}

	private Challenger[] GetCombinedAndSortedChallengers(Challenger[] friends, Challenger[] topRuns)
	{
		return null;
	}

	private Challenger[] GetSortedFriends()
	{
		return null;
	}

	private int getNextChallengerWithHigherScoreIndex(Challenger[] sortedChallengerList, int thisPlayerScore)
	{
		return 0;
	}

	private void Update()
	{
	}

	private int CalculateGapToFriendsScore(int scoreTo, int currentScore)
	{
		return 0;
	}

	private void PassThreshold()
	{
	}

	public void FinishedAnimatingOut()
	{
	}

	public void SetNewChallenger()
	{
	}

	private bool InsertLocalUserHighScore()
	{
		return false;
	}

	private bool InsertLocalUserTopRun()
	{
		return false;
	}

	private bool InsertChallenger()
	{
		return false;
	}

	private void ScaleHelperBackground()
	{
	}
}
