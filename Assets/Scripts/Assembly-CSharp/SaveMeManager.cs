public static class SaveMeManager
{
	public enum ClickAction
	{
		WatchAd = 0,
		SpendKeys = 1
	}

	private const int NUMBER_OF_RUNS_BEFORE_SAVE_ME_VIDEO_FUNCTIONALITY = 1;

	public const int NUMBER_OF_RUNS_BEFORE_SAVE_ME_KEYS_FUNCTIONALITY = 5;

	private const string ONLINESETTINGS_ALWAYS_ON_AD_BUTTON_SAVE_ME = "ad_button_save_me_always_on";

	private const string ONLINESETTINGS_MAX_TIMES_TO_REVIVE_WITH_ADS_IN_A_RUN = "max_times_to_revive_with_ads_in_a_run";

	private const bool ONLINESETTINGS_ALWAYS_ON_AD_BUTTON_DEFAULT_VALUE = true;

	private const int ONLINESETTINGS_MAX_TIMES_TO_REVIVE_WITH_ADS_IN_A_RUN_DEFAULT_VALUE = 2;

	private static int _numberOfKeysNeededToRevive;

	private static int _timesRevivedWithAds;

	private static bool _hasReviveWithAdsBeenAvailableInCurrentRun;

	private static int _amountOfKeysUsedThisRun;

	public static bool isPurchaseMadeFromIngame;

	public static bool isPurchaseRunningIngame;

	public static bool videoIsPlaying { get; set; }

	public static int saveMePopupCountInCurrentRun { get; private set; }

	public static int reviveCountInCurrentRun { get; private set; }

	public static bool revivedWithAds { get; set; }

	public static bool adsFailed { get; set; }

	public static bool adsNotAvailable { get; set; }

	public static bool isRevivalVideoCached => false;

	public static bool buttonAlwaysOnEnabled => false;

	static SaveMeManager()
	{
	}

	public static void IncrementNumberOfUsedKeys(ClickAction source)
	{
	}

	public static float GetTimeOutAnimationDuration()
	{
		return 0f;
	}

	public static void IncrementSaveMePopupCountInCurrentRun()
	{
	}

	public static void IncrementRevivalCountInCurrentRun()
	{
	}

	public static int GetNumberOfKeysToSaveMe()
	{
		return 0;
	}

	public static bool IsReviveWithAdsAvailable()
	{
		return false;
	}

	public static bool HasNotReachedMaxNumberOfTimesToReviveWithAdsInCurrentRun()
	{
		return false;
	}

	public static void ResetSaveMeForNewRun()
	{
	}

	public static bool CanQueueSaveMePopup()
	{
		return false;
	}

	public static bool IsOnlyIntroductionVideosAllowed()
	{
		return false;
	}

	public static void SkipReviveIfPurchaseFailed()
	{
	}

	public static void PostSaveMeClickEvent(ClickAction action)
	{
	}

	public static void RevivePlayer()
	{
	}

	public static void OnFinishedWatchingVideo(string sourcePopup)
	{
	}

	public static void SendReviveIfPurchaseSucceeded()
	{
	}

	private static void HandleOnMenuScreenShown()
	{
	}
}
