using System;
using UI.Popups.WelcomeBackRewardPopupInternal;
using UI.Screens.RewardManagement;

public class WelcomeBackRewardManager
{
	private const int HOURS_IN_A_DAY = 24;

	private const string MIN_HOURS_OFFLINE_TO_SHOW_WELCOME_BACK_REWARD_ONLINE_SETTINGS_KEY = "min_hours_offline_to_show_welcome_back_reward";

	private const float MIN_HOURS_OFFLINE_TO_SHOW_WELCOME_BACK_REWARD_DEFAULT_VALUE = 72f;

	private const string WELCOME_BACK_REWARD_TYPE_ONLINE_SETTINGS_KEY = "welcome_back_reward_type";

	private const CelebrationRewardType WELCOME_BACK_REWARD_TYPE_DEFAULT_VALUE = CelebrationRewardType.keys;

	private const string WELCOME_BACK_REWARD_AMOUNT_ONLINE_SETTINGS_KEY = "welcome_back_reward_amount";

	private const int WELCOME_BACK_REWARD_AMOUNT_DEFAULT_VALUE = 3;

	private static readonly WelcomeBackRewardItem[] _bonusOfferItems;

	private static bool _shouldShowWelcomeBackRewardPopupInThisSession;

	public static CelebrationRewardType welcomeBackRewardType => CelebrationRewardType._notset;

	public static int welcomeBackRewardAmount => 0;

	public static void Init()
	{
	}

	public static void ShowPopupIfNeeded()
	{
	}

	private static bool CanShowPopup()
	{
		return false;
	}

	private static TimeSpan PeriodHasBeenOffline()
	{
		return default;
	}

	private static void OnLastKnownServerTimeChanged()
	{
	}

	private static void OnOnlineSettingsDownloadResult(bool downloadSuccess)
	{
	}

	private static void OnPlayerWentOnline()
	{
	}

	private static float GetMinHoursOfflineToShowWelcomeBackReward()
	{
		return 0f;
	}

	private static void OnPlayerWentOffline()
	{
	}

	public static WelcomeBackRewardItem GetRandomBonusOfferItem()
	{
		return null;
	}

	public static void Log(object message)
	{
	}

	public static void LogWarning(object message)
	{
	}

	public static void LogError(object message)
	{
	}
}
