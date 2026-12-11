using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using InApp;
using Info;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Components.Analytics.Albatross;
using SYBO.Components.Utilities;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class AnalyticsIntegration : SingletonMonoBehaviour<AnalyticsIntegration>, IAnalyticsIntegrationTest, ICoroutineHandler
	{
		public const string PlatformConfig = "android";

		public const string PrefabPath = "Analytics/AnalyticsIntegration";

		public const int UnusedInt = -1;

		public static readonly string AnalyticsUserIdPersistedDefault;

		public static readonly string PreviousClientVersionPersistedDefault;

		public static readonly int GamesSinceFlushPersistedDefault;

		public static readonly int CurrentSessionPersistedDefault;

		public static readonly string OperatingSystemPersistedDefault;

		public static readonly string DeviceIDPersistedDefault;

		public static readonly string OSLanguagePersistedDefault;

		public static readonly DeviceInfo.PerformanceLevel PerformanceLevelPersistedDefault;

		public static readonly int GpuScorePersistedDefault;

		public static readonly string OnlineSettingsLocalePersistedDefault;

		public static readonly string UnhandledAbTestDataPersistedDefault;

		public static readonly SampleState SampleStateDefault;

		private const long ForegroundChangeThresholdMsTicks = 2000L;

		private const int MenuScreenHistoryCountTracked = 4;

		private const int MenuScreenHistoryCountReported = 3;

		private const float MaxFrameTimeSampleRangeMs = 2000f;

		private const int NoAbTestSegmentDefault = -1;

		private const string PrefsKeyPersistedLeavesForegroundTime = "LeavesForegroundTime";

		private static readonly string PrefsKeyPersistedLeavesForegroundTimeDefault;

		private const string PrefsKeyPersistedLeavesForegroundSessionDelta = "LeavesForegroundSessionDelta";

		private const int PrefsKeyPersistedLeavesForegroundSessionDeltaDefault = -1;

		private const int persistedSessionEventNumberDefault = -1;

		public const string OSKeyAnalyticsEnabled = "sybo_analytics_enabled";

		private const bool OSKeyAnalyticsEnabledDefault = false;

		public const string OSKeyAnalyticsFlushEnabled = "sybo_analytics_flush_enabled";

		private const bool OSKeyAnalyticsFlushEnabledDefault = true;

		public const string OSKeySamplingThreshold = "sybo_analytics_sampling_threshold";

		private const float OSKeySamplingThresholdDefault = 0f;

		public const string OSKeyEndpointBaseUrl = "sybo_analytics_endpoint_baseurl";

		private const string OSKeyEndpointBaseUrlDefault = null;

		public const string OSKeyMaxGamesWithoutFlush = "sybo_analytics_max_games_without_flush";

		private const int OSKeyMaxGamesWithoutFlushDefault = 10;

		public const string OSKeyGamesInSessionBeforeFirstFlush = "sybo_analytics_games_in_session_before_first_flush";

		private const int OSKeyGamesInSessionBeforeFirstFlushDefault = 1;

		public const string OSKeyOnlyValidatedPurchases = "sybo_analytics_only_validated_purchases";

		private const bool OSKeyOnlyValidatedPurchasesDefault = true;

		[SerializeField]
		private AnalyticsSettings _settings;

		[SerializeField]
		private float _samplingKey;

		[SerializeField]
		private SampleState _sampleState;

		[SerializeField]
		private bool _useDebugSettings;

		[SerializeField]
		private bool _useDebugSettingsOnce;

		[SerializeField]
		private AnalyticsSettings _debugSettings;

		private bool _usedDebugSettings;

		private SessionTracker _sessionTracker;

		private long _msTicksAtCurrentSessionStart;

		private AnalyticsManager _manager;

		private int _lastSession;

		private int _lastGameIdInSession;

		private bool _isRunInProgress;

		private bool _isReadyToPostGameEvents;

		private bool _hasUnflushedPurchaseEvent;

		private bool _waitingToInitialize;

		private bool _subscribedEventPostingHandlers;

		private bool _subscribedToFrontScreenEvent;

		private bool _subscribedToInAppManager;

		private static bool _jsonClassInfoCached;

		private string _menuScreenLast;

		private Queue<string> _menuScreenQueue;

		private IPerformanceTracker _performanceProvider;

		private long _cachedMissionSkipPurchaseId;

		[CompilerGenerated]
		private static Action<ISubwayBaseEvent> m_OnEventPosted;

		AnalyticsManager IAnalyticsIntegrationTest.Manager => null;

		public AnalyticsSettings DebugSettings => null;

		public bool OnlyValidatedPurchases => false;

		private bool IsSupportedOnDevice => false;

		private bool IsPartOfSample => false;

		private bool IsActive => false;

		private int GameCountInSession => 0;

		public static event Action<ISubwayBaseEvent> OnEventPosted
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

		static AnalyticsIntegration()
		{
		}

		private void Start()
		{
		}

		private static void ABTestManager_OnTagAdded(string testTag, int segmentIndex)
		{
		}

		private void UIScreenController_OnAwake()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void OnlineSettings_OnDownloaded(bool success)
		{
		}

		private void InitializeSettings()
		{
		}

		private void InitializeSampleState()
		{
		}

		private void InitializeFromSettings()
		{
		}

		private static void CacheJsonClassInfo()
		{
		}

		private bool HasUserInPlayerInfo()
		{
			return false;
		}

		private void UpdateEndpoint()
		{
		}

		private PostAnalyticsProvider CreatePostAnalyticsProvider()
		{
			return null;
		}

		private void UpdateEventHandlersPostingAnalyticsEvents(bool subscribe)
		{
		}

		private void UpdateFrontScreenHandler(bool subscribe)
		{
		}

		private void Initialize()
		{
		}

		private void InitializeManager()
		{
		}

		private static string GetNewUserId()
		{
			return null;
		}

		private string GetUserAgentString()
		{
			return null;
		}

		private void AddUserToSample(JoinedSampleSource joinedSampleSource, long sourceId)
		{
		}

		private void PostJoinedSampleEvent(JoinedSampleSource joinedSampleSource, long sourceId)
		{
		}

		private string GetDeviceID()
		{
			return null;
		}

		private void PostDeviceInfoIfDataChanged()
		{
		}

		private void OnValidate()
		{
		}

		private void Reset()
		{
		}

		private void OnApplicationFocus(bool focusStatus)
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnApplicationPause(bool pauseStatus)
		{
		}

		public void Flush()
		{
		}

		private void PostSessionAndForegroundEvents()
		{
		}

		private bool IsTicksSinceLastActiveOverForegroundChangeThreshold(long msTicksSinceLastActive)
		{
			return false;
		}

		private void PostLeavesForegroundEvent(bool skipTimeThresholdCheck)
		{
		}

		private int GetIncrementedSessionID()
		{
			return 0;
		}

		private int GetSessionID()
		{
			return 0;
		}

		private int GetSessionDelta()
		{
			return 0;
		}

		private int GetIncrementedSessionEventNumber()
		{
			return 0;
		}

		private float GetSamplingKey()
		{
			return 0f;
		}

		private static string GetOperatingSystem()
		{
			return null;
		}

		private static string GetPlatformVendor()
		{
			return null;
		}

		private void PostEvent<T>(T eventData, bool ignoreSampleCheck = false) where T : AnalyticsEvent
		{
		}

		private void Game_OnMenuScreenShown()
		{
		}

		private void Game_OnGameStarted()
		{
		}

		private void Game_OnRunStarted(bool wasPlayerRevived, bool revivedWithAds, bool adsWasAvailable, bool adsFailed)
		{
		}

		private void Game_OnGameEnded()
		{
		}

		private void FlushIfNeeded()
		{
		}

		private void LogRunSummary()
		{
		}

		private void Game_OnPlayerDied(bool wasPlayerAutoRevived)
		{
		}

		private void UIScreenController_OnChangedScreen(string screenName)
		{
		}

		private void PurchaseHandler_OnIngameCurrencyPurchaseCompleted(object sender, PurchaseHandler.SyboInGameCurrencyPurchaseEventArgs e)
		{
		}

		private void InAppManager_OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}

		private void OnRewardConsumablesWithVideo(InAppItemModel.ItemType type, int amount)
		{
		}

		private string GetMenusBeforeString(bool excludeLastMenuIfNotPurchaseOrigin)
		{
			return null;
		}

		private bool IsRewardMysteryBox(CelebrationReward reward)
		{
			return false;
		}

		private void RewardManager_OnMysteryBoxAddedForUnlock(CelebrationReward reward)
		{
		}

		private void RewardManager_OnRewardPaidOut(CelebrationReward reward)
		{
		}

		private void OnDoubleCoinsReceived(CelebrationReward reward)
		{
		}

		private void CelebrationPopup_OnRewardMultiplied(CelebrationReward reward)
		{
		}

		private void PlayerInfo_OnDailyLetterCoinsRewarded(int amount)
		{
		}

		private void OfferWallManager_OnPendingRewardsReceived(int rewardAmount)
		{
		}

		private int GetPendingRewardAmount()
		{
			return 0;
		}

		private void EarnCoinsData_OnRewardURLOpened(string id, int coinAmount)
		{
		}

		private void FacebookRewardsPopup_OnFacebookRewardPaidOut(FacebookRewardsInfo.FacebookRewardType rewardType, int amount)
		{
		}

		private void FacebookRewardsPopup_OnFacebookCharacterReceived(Characters.CharacterId characterId, int outfitIndex)
		{
		}

		private void FriendHelperCrew_OnFriendCoinsReceived(int coinAmount)
		{
		}

		private void CharacterNameEventManager_OnCharacterSkippedWithKeys(Characters.CharacterId characterId, int amount)
		{
		}

		private void CharacterNameEventManager_OnCharacterSkippedWithVideo(Characters.CharacterId characterId)
		{
		}

		private void PostCharacterSkippedEvent(Characters.CharacterId characterId, ObtainableItemSource sourceType, long sourceId = -1L)
		{
		}

		private void MissionManager_OnMissionComplete(string message, int missionIndex)
		{
		}

		private void MissionManager_OnMissionSkipped(bool skippedWithVideo, int missionIndex)
		{
		}

		private void HandleNewAbTestTags()
		{
		}

		private void HandlePromotionCodeConfirmed(object sender, PromoCodeEventArgs e)
		{
		}

		private void CloudSave_OnDisableCloudSave()
		{
		}

		private void CloudSave_OnRestore()
		{
		}

		private void LogWarningIfWindowsPhone()
		{
		}

		void IAnalyticsIntegrationTest.SimulateOnlineSettingsDownload()
		{
		}

		void IAnalyticsIntegrationTest.GenerateFakeSessionEvents(int count)
		{
		}

		void ICoroutineHandler.StartCoroutine(IEnumerator coroutine)
		{
		}
	}
}
