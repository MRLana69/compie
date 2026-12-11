using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AppRefresh;
using Kiloo.Common.HTTP;
using UnityEngine;

namespace TopRun.Internal
{
	internal class Manager : IManager, ITournamentPlayerManager
	{
		private delegate IList ParticipantSelector(TournamentData tour);

		private delegate void ParticipantSetter(TournamentData tour, IList list);

		private delegate void TimestampSetter(TournamentData tour, DateTime? timestamp);

		private enum FacebookLoginResult
		{
			Success = 0,
			Failed = 1,
			NotFound = 2
		}

		private Dictionary<string, Player> _currentTournamentPlayers;

		private Rank[] _currentTournamentRanks;

		private bool _fetchingNewTournament;

		private bool _isRefreshingTournament;

		private bool _isRefreshPending;

		private long _lastFriendsUpdate;

		private long _lastTournamentUpdate;

		private IList<string> _lastTournamentUpdateParticipantsPublicKeys;

		private bool _pauseRefreshing;

		[CompilerGenerated]
		private EventHandler<TournamentChangedEventArgs> m_tournamentChanged;

		[CompilerGenerated]
		private EventHandler<PlayerInfoChangedEventArgs> m_playerInfoChanged;

		private ManagerData managerData => null;

		private RanksData rankData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private PlayerIdsData playerIdData => null;

		public string country
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int multiplier => 0;

		public int highScore => 0;

		public bool canSubmitScore => false;

		public bool isRefreshing => false;

		public bool pauseRefreshing
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool hasFetchedTournament => false;

		public int score => 0;

		public IRank rank { get; private set; }

		public DateTime nextTournamentFetchTime => default;

		public ITournament tournament { get; private set; }

		private float requestTimeout => 0f;

		private float requestProfileImageTimeout => 0f;

		private float requestMinBackOffTime => 0f;

		private float requestMaxBackOffTime => 0f;

		private int facebookFriendPublicKeyExpirySecondsMin => 0;

		private int facebookFriendPublicKeyExpirySecondsMax => 0;

		private int maxFriendPublicKeyRequestsToSend => 0;

		public event EventHandler<TournamentChangedEventArgs> tournamentChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event EventHandler<PlayerInfoChangedEventArgs> playerInfoChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void AppHasRefreshed(RefreshType refreshType)
		{
		}

		private DateTime GetRandomisedPlayerIdExpiry()
		{
			return default;
		}

		private void InitializeCurrentTournamentPlayers()
		{
		}

		private void AddCurrentTournamentParticipantsToCurrentTournamentPlayers()
		{
		}

		private void AddFacebookFriendsWithIdsToCurrentTournamentPlayers()
		{
		}

		public IRank GetPlayerRank(string facebookId)
		{
			return null;
		}

		public void FetchNextTournament()
		{
		}

		public void RefreshTournament()
		{
		}

		public void SubmitScore(int scoreToSubmit, DateTime gameStartedTime)
		{
		}

		public IPlayer GetPlayerByPublicKey(string publicKey)
		{
			return null;
		}

		internal static void ClearSavedData()
		{
		}

		private void FirePlayerInfoChangedEvent(IPlayer player)
		{
		}

		private void FireTournamentChangedEvent(bool wasUpdated, bool didChange)
		{
		}

		private string MakeApiURL(string apiResource)
		{
			return null;
		}

		private string FindFacebookIdFromPublicKey(string publicKey)
		{
			return null;
		}

		private static TimeSpan GetClientTimeOffset(IRequest request)
		{
			return default;
		}

		private void CompleteRefreshProcess(bool isNewTournament)
		{
		}

		private IEnumerator RefreshTournamentCoroutine()
		{
			return null;
		}

		private IEnumerator InProcessRefreshTournamentCoroutine()
		{
			return null;
		}

		private int PropagateUnsubmittedScore()
		{
			return 0;
		}

		private void InProcessFetchNextTournament()
		{
		}

		private IList<FacebookProfile> GetFacebookFriendsToRequestPublicKeysFor()
		{
			return null;
		}

		private IList<Player> GetFacebookFriendsWithPublicKeysAsPlayers()
		{
			return null;
		}

		private IEnumerator RequestPlayersByFacebookIds()
		{
			return null;
		}

		private bool HandleFindMatchedPlayersResponse(IRequest request, ParticipantSelector participantSelector, ParticipantSetter participantSetter, TimestampSetter timestampSetter)
		{
			return false;
		}

		private IEnumerator RequestFindMatchedPlayers()
		{
			return null;
		}

		private int GetAmountOfChallengersToRequest()
		{
			return 0;
		}

		private IEnumerator RequestFindMatchedPlayersByCurrentScore()
		{
			return null;
		}

		private void GetMissingFacebookInfo()
		{
		}

		private IEnumerator GetMissingFacebookInfoCoroutine()
		{
			return null;
		}

		private bool IsFacebookIDInvalid(string facebookId)
		{
			return false;
		}

		private Coroutine DownloadFacebookImage(string facebookId, Action<Texture2D> onComplete)
		{
			return null;
		}

		private List<Player> GetTournamentPlayersWithMissingFacebookInfo()
		{
			return null;
		}

		private void PurgeSelfFromParticipants()
		{
		}

		private void PurgeUnneededIds()
		{
		}

		private IEnumerator RequestTournamentData(Action<bool> onComplete)
		{
			return null;
		}

		private IEnumerator RequestNextTournamentFetchTime()
		{
			return null;
		}

		private IList<string> GetPublicKeysForPlayersWeHaveNotRequestedRanksFor()
		{
			return null;
		}

		private IEnumerator RequestRanksForPlayers()
		{
			return null;
		}

		private IEnumerator RequestSubmitScoreCoroutine(int scoreToSubmit, bool isRetry, bool previouslySavedScore)
		{
			return null;
		}

		private string GetFacebookIdFromSocialManager()
		{
			return null;
		}

		private string GetNameFromSocialManager()
		{
			return null;
		}

		private IEnumerator RefreshKeysIfNecessary()
		{
			return null;
		}

		private IEnumerator LoginOrRegisterFacebook()
		{
			return null;
		}

		private IEnumerator LoginOrCreatePlayer()
		{
			return null;
		}

		private IEnumerator RequestFacebookLogin(Action<FacebookLoginResult> onComplete)
		{
			return null;
		}

		private IEnumerator RequestCreatePlayer()
		{
			return null;
		}

		private IEnumerator RequestFacebookRegister()
		{
			return null;
		}

		private void ClearKeys()
		{
		}

		public static string QuoteString(string s)
		{
			return null;
		}

		public static void LogError(object msg)
		{
		}

		public static void LogWarning(object msg)
		{
		}

		public static void Log(object msg)
		{
		}
	}
}
