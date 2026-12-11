using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using Kiloo.Common.Backend.PurchaseValidation;
using UI.DoubleCoinsVideo;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Screens
{
	public class GameOverScreen : RunStartScreen
	{
		public enum ActiveTabState
		{
			GameOver = 0,
			LeaderBoard = 1,
			TopRun = 2
		}

		[SerializeField]
		private UIWidget _topContainer;

		[SerializeField]
		private GameObject _tabAreaBackground;

		[SerializeField]
		private UISprite _gameOverTabActive;

		[SerializeField]
		private UISprite _gameOverTabInactive;

		[SerializeField]
		private GameObject _gameOverContent;

		[SerializeField]
		private UIWidget _middleAnchor;

		[SerializeField]
		private UILabel _topScoreLabel;

		[SerializeField]
		private UILabel _scoreLabel;

		[SerializeField]
		private HorizontalLayout _coinsHorizontalLayout;

		[SerializeField]
		private UILabel _coinsLabel;

		[SerializeField]
		private UILabel _collectedCoinLabel;

		[SerializeField]
		private GameObject _characterDayEffects;

		[SerializeField]
		private UI.DoubleCoinsVideo.DoubleCoinsVideo _doubleUpPanel;

		[SerializeField]
		private GameObject _doubleCoinsPanel;

		[SerializeField]
		private UILabel _doubleCoinsButtonLabel;

		[SerializeField]
		private GameObject _doubleCoinsActive;

		[SerializeField]
		private GameObject _doubleCoinsActiveStar;

		private Animation[] _doubleCoinActiveStarElements;

		[SerializeField]
		private UILabel _doubleCoinsActiveLabel;

		[SerializeField]
		private UILabel _doubleCoinsBannerTitle;

		[SerializeField]
		private UIWidget _friendsListContainer;

		[SerializeField]
		private Transform _doubleCoinsBanner;

		[SerializeField]
		private Transform _doubleUpBanner;

		[SerializeField]
		private UISprite _leaderboardTabActive;

		[SerializeField]
		private UISprite _leaderboardTabInactive;

		[SerializeField]
		private GameObject _leaderboardNotification;

		[SerializeField]
		private GameObject _leaderboardContent;

		[SerializeField]
		private UIWidget _leaderboardContentPrefab;

		[SerializeField]
		private UISprite _topRunTabActive;

		[SerializeField]
		private UISprite _topRunTabInactive;

		[SerializeField]
		private GameObject _topRunNotification;

		[SerializeField]
		private GameObject _topRunContent;

		[SerializeField]
		private UIWidget _topRunContentPrefab;

		[SerializeField]
		private UISprite _playButtonFill;

		[SerializeField]
		private UIButtonOverlayOff _playButtonOverlayOff;

		[SerializeField]
		private UILabel _homeButtonLabel;

		[SerializeField]
		private UILabel _boostsButtonLabel;

		[SerializeField]
		private UILabel _playButtonLabel;

		[SerializeField]
		private BreadCrumbHelper _breadcrumb;

		private const string GAMEOVER_SCREEN_DEBUG_TAG = "[GameOver Screen]: ";

		private const string SCREEN_FLURRY_NAME = "GameoverUI";

		private const uint DEFAULT_COUNTER_EXPIRE_TIME = 72000u;

		private const uint DEFAULT_TOTAL_SHOW_SLOTS = 5u;

		private const uint DEFAULT_ACTIVE_SHOW_SLOT = 1u;

		private const string INTERSTITIAL_GAMEOVER_COUNTER_EXPIRE_TIME = "interstitial_game_over_counter_expire_time";

		private const string INTERSTITIAL_GAMEOVER_TOTAL_SHOW_SLOTS = "interstitial_game_over_total_show_slots";

		private const string INTERSTITIAL_GAMEOVER_ACTIVE_SHOW_SLOT = "interstitial_game_over_active_show_slot";

		private const string RATING_POPUP_ENABLED_ONLINESETTINGS_KEY = "rating_popup_enabled";

		private const bool RATING_POPUP_ENABLED_DEFAULT_VALUE = true;

		private const string RATING_POPUP_RUN_LIMIT_ONLINESETTINGS_KEY = "rating_popup_run_limit";

		private const int RATING_POPUP_RUN_LIMIT_DEFAULT_VALUE = 10;

		private const int STACKED_FRIEND_LIST_Y_POS = 94;

		private const int DEFAULT_FRIEND_LIST_Y_POS = -9;

		private const int GAMEOVER_DOUBLE_UP_VIDEO_MIN_PAYOUT = 500;

		private const float DOUBLE_COIN_STAR_ANIMATION_PAUSE = 4f;

		private const float TALLEST_ASPECT_RATIO = 0.46f;

		private const float WIDEST_ASPECT_RATIO = 0.75f;

		private const float TALLEST_ASPECT_OFFSET = 50f;

		private const float WIDEST_ASPECT_OFFSET = 10f;

		private const string EVENT_ARG_HOME_BUTTON_CLICKED_VALUE = "Home";

		private const string EVENT_ARG_BOOSTS_BUTTON_CLICKED_VALUE = "Boosts";

		private const string EVENT_ARG_PLAY_BUTTON_CLICKED_VALUE = "Play";

		private int _scoreFrom;

		private int _scoreTo;

		private int _coinboxFrom;

		private int _coinboxTo;

		private int _collectedCoinsFrom;

		private int _collectedCoinsTo;

		private int _counter;

		private int _facebookShowCounter;

		private bool _isNewHighscore;

		private bool _hasBeenSetupAfterAGame;

		private bool _countingUpCoins;

		private bool _hasDoubledCoinsThisRun;

		private bool _hasSeenLeaderboardTab;

		private bool _hasSeenTopRunTab;

		private bool _firstBannerShowAttempt;

		private bool _hasAttemptedToShowAdOnTopOfPopup;

		private int _coinsConvertedToScore;

		private DateTime _lastCountUpTimeStamp;

		private ActiveTabState _initialTab;

		private ActiveTabState _currentActiveTab;

		private ScoreCounterSoundPlayer _scoreCounterSoundPlayer;

		private IEnumerator _countUpCoroutine;

		private IEnumerator _reloadFriendsCoroutine;

		private Dictionary<string, string> _doubleCoinsVideoAttemptParams;

		private Dictionary<string, string> _doubleCoinsVideoResultParams;

		private GameOverFriendsListHandler _gameOverFriendsListHandler;

		private IEnumerator _doubleCoinStarCoroutine;

		[CompilerGenerated]
		private static Action m_onGameOverScreenShown;

		[CompilerGenerated]
		private static Action m_onAnchorsUpdated;

		[CompilerGenerated]
		private static Action<float> m_onBottomElementsSetup;

		[CompilerGenerated]
		private Action<ActiveTabState> m_onTabChanged;

		[CompilerGenerated]
		private static Action m_onCountUpStarted;

		public ActiveTabState activeTab => ActiveTabState.GameOver;

		public static event Action onGameOverScreenShown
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

		public static event Action onAnchorsUpdated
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

		public static event Action<float> onBottomElementsSetup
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

		public event Action<ActiveTabState> onTabChanged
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

		public static event Action onCountUpStarted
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

		private void OnEnable()
		{
		}

		protected override void Init()
		{
		}

		private void OnDestroy()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void OnApplicationPause(bool pause)
		{
		}

		private void ChangeTab(ActiveTabState newTab, bool overrideChange = false)
		{
		}

		[UsedImplicitly]
		public void GameOverTabTapped()
		{
		}

		[UsedImplicitly]
		public void LeaderboardTabTapped()
		{
		}

		[UsedImplicitly]
		public void TopRunTabTapped()
		{
		}

		private void OnTabChanged(ActiveTabState newTab)
		{
		}

		private void UpdateNotificationStickers()
		{
		}

		private bool HasBeatenFriend()
		{
			return false;
		}

		[UsedImplicitly]
		public void OnDoubleCoinsClicked()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}

		private void OnVideoClosed(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		private void OnLastPopupClosed()
		{
		}

		private void OnPopupClosed(string popupName)
		{
		}

		private void OnFriendsChanged()
		{
		}

		private void InAppManager_OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}

		[UsedImplicitly]
		public void LogOnHomeClicked()
		{
		}

		[UsedImplicitly]
		public void LogOnBoostsClicked()
		{
		}

		[UsedImplicitly]
		public void LogOnPlayClicked()
		{
		}

		private void AnimateBannerStars()
		{
		}

		private void UpdateDoubleCoinsActive()
		{
		}

		private void StopDoubleCoinsStarAnimation()
		{
		}

		private IEnumerator PlayDoubleCoinStarAnimations()
		{
			return null;
		}

		private void HandleSafeArea()
		{
		}

		private bool IsTallAspect()
		{
			return false;
		}

		private float GetScreenAspect()
		{
			return 0f;
		}

		private float CalculateModelOffset()
		{
			return 0f;
		}

		private void HideEventStarsIfNecessary()
		{
		}

		private void SetupBottomElements()
		{
		}

		private void SetupMiddleElements()
		{
		}

		private bool ShouldEnableCharacterDayEventElements(IEventManager activeEventManager)
		{
			return false;
		}

		private void SetUpEventUIElements()
		{
		}

		private void ChangePlayButtonState()
		{
		}

		public void SetupBeforeMysteryBox()
		{
		}

		public void SetupAfterMysteryBox()
		{
		}

		private void PushNewHighScoreCelebrationScreen()
		{
		}

		private void ReloadFriends()
		{
		}

		private IEnumerator CorouReloadFriends(bool framedelay)
		{
			return null;
		}

		private void CountUpCompleted()
		{
		}

		private bool IsAllowedToShowInterstitial()
		{
			return false;
		}

		private void OnPopupShown(string popupName)
		{
		}

		public void StopCoinsCountUp()
		{
		}

		private IEnumerator CountUpCoins()
		{
			return null;
		}

		private IEnumerator CountUpDoubleCoinsVideo(int coinsToPayout)
		{
			return null;
		}

		private void SetupBottomAndMiddleElements()
		{
		}

		private void SetupFriendListIfNecessary(bool bannerActive)
		{
		}

		private void ClearBottomContent()
		{
		}

		private void ToggleDoubleUpVideoBanner()
		{
		}

		private void ToggleDoubleCoinsBanner()
		{
		}

		private void ToggleFriendsList()
		{
		}

		private void SetupDoubleCoinsBanner()
		{
		}

		private bool SetupDoubleUpBanner(int coinsCollectedTotal, bool forceShow = false)
		{
			return false;
		}

		private bool HasAdFill()
		{
			return false;
		}

		public override string GetFlurryName()
		{
			return null;
		}

		private void LogError(string msg)
		{
		}

		private void Log(string msg)
		{
		}
	}
}
