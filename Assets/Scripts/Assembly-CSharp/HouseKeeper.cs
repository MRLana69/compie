using System;
using System.Collections;
using System.Runtime.CompilerServices;
using AppRefresh;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UnityEngine;

public class HouseKeeper : MonoBehaviour
{
	public delegate void OnLateUpdate();

	private const string APPLICATION_AUTHENTICITY_KEY = "applicationAuthenticity";

	private const string SFX_BEFORE_APPLICATION_LOSTFOCUS = "sfxBeforeLostFocus";

	private const string MUSIC_BEFORE_APPLICATION_LOSTFOCUS = "musicBeforeLostFocus";

	private const string RTL_ALIGNED_LANGUAGES_REGEX = "\\p{IsArabic}|\\p{IsHebrew}|\\p{IsSyriac}|\\p{IsThaana}";

	private bool _hasAddedAgeRestrictionEventListener;

	private static bool _onlineServicesInitialized;

	private int[] _dailyKeysBrackets;

	private int[] _dailyHighscoreBrackets;

	private int[] _consumableHoverboardBrackets;

	private int[] _headstartBrackets;

	private int[] _scoreBoosterBrackets;

	private const string ANDROID_IN_APP_BILLING_GAMEOBJECT_NAME = "InAppBillingAndroidGameObject";

	private static Action<bool> delegateFacebookPayoutPopupAction;

	private const float MIN_REFRESH_INTERVAL = 3600f;

	private const string REFRESH_INTERVAL_KEY = "refreshinterval";

	private static float _onlineSettingsLastDownloadTime;

	[CompilerGenerated]
	private static OnLateUpdate m_onLateUpdate;

	[CompilerGenerated]
	private static Action m_secondFrameEnded;

	public static event OnLateUpdate onLateUpdate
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

	public static event Action secondFrameEnded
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

	[UsedImplicitly]
	private void Awake()
	{
	}

	private void OnAppHasRefreshed(RefreshType refreshType)
	{
	}

	private void InitLocale()
	{
	}

	[UsedImplicitly]
	private void LateUpdate()
	{
	}

	private IEnumerator Start()
	{
		return null;
	}

	private IEnumerator OnSecondFrameEnded()
	{
		return null;
	}

	private void DebugSimulateFpsSpikes()
	{
	}

	private void AddFpsCounter()
	{
	}

	private void LogApplicationAuthenticity()
	{
	}

	private void HookUpListenersToOnlineSettings()
	{
	}

	private void OnOnlineSettingsSetupFinished()
	{
	}

	private void OnOnlineSettingsDownloadedWithResult(bool result)
	{
	}

	private void InitializeAdsSystem()
	{
	}

	public static void InitOnlineServicesIfNeeded()
	{
	}

	private void RefreshTopRun()
	{
	}

	private void RegisterAllBundlesDownloaded()
	{
	}

	private void RegisterLocalNotificationStatus()
	{
	}

	private void RegisterReminderStatus()
	{
	}

	private void RegisterDailyActiveCharacter()
	{
	}

	private void RegisterDailyActiveBoard()
	{
	}

	private void RegisterDailyCoinsAmount()
	{
	}

	private void RegisterDailyKeysAmount()
	{
	}

	private void RegisterDailyHighscoreReport()
	{
	}

	private void RegisterFacebookStatus()
	{
	}

	private string RoundUpToTargetValue(int total, int factor)
	{
		return null;
	}

	private void RegisterDevicePerformanceLevel()
	{
	}

	private void RegisterOwnedCharactersAndOutfits()
	{
	}

	private void IncrementTypeOfOwnedCharacter(Characters.CharacterId character, ref int regularCharactersOwned, ref int limitedCharactersOwned, ref int tokenCharactersOwned, ref int facebookCharactersOwned)
	{
	}

	private void IncrementOwnedOutfits(Characters.CharacterId character, ref int outfitsOwned)
	{
	}

	public void RegisterOwnedHoverboardsAndAbilities()
	{
	}

	private void RegisterOwnedConsumableHoverboards()
	{
	}

	private void RegisterOwnedHeadstarts()
	{
	}

	private void RegisterOwnedScoreBoosters()
	{
	}

	private void RegisterTotalAmountOfFinishedDiamondAwards()
	{
	}

	private void RegisterTotalAmountOfFinishedGoldAwards()
	{
	}

	private void RegisterTotalAmountOfFinishedSilverAwards()
	{
	}

	private void RegisterBundleIdentifier()
	{
	}

	private void RegisterLocale()
	{
	}

	private string GetBracketForValue(int value, int[] bracket, bool withDetailedFirstBracket)
	{
		return null;
	}

	private void RegisterFirstInstallDate()
	{
	}

	private void PostFlurryEventsOnceADay()
	{
	}

	[UsedImplicitly]
	private void OnApplicationPause(bool pause)
	{
	}

	[UsedImplicitly]
	private void OnApplicationQuit()
	{
	}

	private int GetNumberOfDaysSinceLastPlay()
	{
		return 0;
	}

	private bool IsDateToday(DateTime lastDate)
	{
		return false;
	}

	private void CancellAllLocalNotifications()
	{
	}

	private void ScheduleLocalNotificationsIfNecessary()
	{
	}

	private void ScheduleDailyWordNotificationIfNecessary()
	{
	}

	private void ScheduleTopRunNotificationIfNecessary()
	{
	}

	private void ScheduleDailyVideoNotificationIfNecessary()
	{
	}

	private void ScheduleDailyGiftNotificationIfNecessary()
	{
	}

	private void ScheduleNotification(DateTime time, string title, string message)
	{
	}

	private string GetLocalNotificationMessage()
	{
		return null;
	}

	public static string FormatMessageWithNameIfPossible(string unidentifiedMessageID, string identifiedMessageID, params object[] extraFormatArgs)
	{
		return null;
	}

	[UsedImplicitly]
	private static void MakeIOSNativeLog(string logMessage, string stackTrace, LogType type)
	{
	}

	private void OnFriendsConsolidated(bool success)
	{
	}

	private static void TriggerActionForFacebookPayout(bool isLoggedInToFacebook)
	{
	}

	private static void QueueFacebookPayoutPopupIfNeeded(bool isLoggedInToFacebook)
	{
	}

	public static void SetFacebookPayoutAction(Action<bool> action)
	{
	}

	public static void SetFacebookPayoutActionToDefault()
	{
	}

	public static void SaveAudioOptionsBeforeVideoAds(bool sfxEnabled, bool musicEnabled)
	{
	}

	public static void DeleteSoundOptionBeforeVideoAds()
	{
	}

	public static void TryRestoreSoundOptionAfterLostFocusIfNeeded()
	{
	}

	private void VerifyCharactersAndBoardsAmount()
	{
	}

	public static void RefreshOnlineSettingsAndInappsIfNeeded()
	{
	}

	private void OnOpenedThroughNotification(Notification notification)
	{
	}

	private void LogApplicationWasLaunchedFromNotification(string message, string type = "", string jobID = "")
	{
	}

	private static void LogError(string msg, UnityEngine.Object context = null)
	{
	}

	private static void LogWarning(string msg, UnityEngine.Object context = null)
	{
	}

	private static void Log(string msg, UnityEngine.Object context = null)
	{
	}
}
