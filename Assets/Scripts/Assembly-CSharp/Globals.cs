using System.Collections.Generic;
using Info;
using SYBO.Subway.Info;
using UI.Screens.RewardManagement;
using UI.VideoAdPrizes;
using UnityEngine;

public class Globals
{
	public enum BuildPurpose
	{
		UNDEFINED = 0,
		DEV = 1,
		QA = 2,
		LIVE = 3,
		REGRESSION = 4
	}

	public enum LogInState
	{
		Offline = 0,
		Facebook = 1,
		GameCenter = 2,
		Both = 3
	}

	private class AddedAnimationEventInfo
	{
		public Animation animation;

		public string clipName;

		public float time;

		public string functionName;

		public AddedAnimationEventInfo(Animation animation, string clipName, float time, string functionName)
		{
		}
	}

	public static readonly bool DEBUG;

	public static readonly bool DEBUG_POPUP;

	public const bool DEBUG_SOCIAL_MANAGER_SERVER = false;

	public static BuildPurpose BUILD_PURPOSE;

	public static int DEFAULT_BUNDLES_VERSION;

	public static readonly bool DEBUG_SETTINGS;

	public static readonly bool DEBUG_POPUP_TESTOLOGY;

	public static bool DEBUG_USE_ONLINESETTINGS_TESTTIME;

	public static bool DEBUG_USE_ONLINESETTINGS_SET;

	public static string ONLINESETTINGS_SET;

	public static readonly bool DEBUG_FREE_PURCHASES;

	public static bool DEBUG_ALL_CHARS;

	public static bool DEBUG_ALL_BOARDS;

	public static bool DEBUG_DISPLAY_ALL_CHARS;

	public static bool DEBUG_DISPLAY_ALL_BOARDS;

	public static bool DEBUG_FREE_INAPP_PURCHASE;

	public static bool DEBUG_SKIP_VIDEO_ADS;

	public static readonly bool DEBUG_DISABLE_HOVERBOARD;

	public static readonly bool DEBUG_DISABLE_JETPACK;

	public static readonly bool DEBUG_SKIP_TUTORIAL_IN_EDITOR;

	public static bool DEBUG_USE_DEBUG_LOGIN_STATE;

	public static readonly bool DEBUG_USE_FAKE_ONLINE_SETTINGS;

	public static readonly bool DEBUG_USE_FAKE_NEW_ONLINE_SETTINGS;

	public static bool DEBUG_ENABLE_WATERMARK;

	public static readonly bool DEBUG_OVERRIDE_ONLINE_SETTINGS_URL;

	public static readonly bool DEBUG_OVERRIDE_NEW_ONLINE_SETTINGS_URL;

	public static readonly bool DEBUG_USE_TEST_AD_CONSTANTS;

	public static bool DEBUG_SHOW_FRONT_SCREEN_IF_NEW_USER;

	public static bool DEBUG_INTERSTITIAL_PROVIDERS;

	public static bool DEBUG_INTERSTITIAL_PROVIDER_CHARTBOOST;

	public static bool DEBUG_INTERSTITIAL_PROVIDER_INMOBI;

	public static bool DEBUG_INTERSTITIAL_PROVIDER_SUPERSONIC;

	public static bool DEBUG_INTERSTITIAL_PROVIDER_FACEBOOK;

	public static bool DEBUG_INTERSTITIAL_PROVIDER_MOBVISTA;

	public static bool DEBUG_INTERSTITIAL_PROVIDER_SUPERAWESOME;

	public static bool DEBUG_INTERSTITIAL_PROVIDERS_IGNORE_GRACE_PERIOD;

	public static bool DEBUG_INTERSTITIAL_PROVIDERS_IGNORE_TIME_LIMIT;

	public static bool DEBUG_INTERSTITIAL_PROVIDERS_IGNORE_IMPRESSION_LIMIT;

	public static bool DEBUG_INTERSTITIAL_PROVIDERS_IGNORE_IN_APP_PURCHASES;

	public static bool DEBUG_INTERSTITIAL_IN_EDITOR;

	public static bool DEBUG_VIDEOADS_PROVIDERS;

	public static bool DEBUG_VIDEOADS_PROVIDERS_ADCOLONY;

	public static bool DEBUG_VIDEOADS_PROVIDERS_VUNGLE;

	public static bool DEBUG_VIDEOADS_PROVIDERS_TAPJOY;

	public static bool DEBUG_VIDEOADS_PROVIDERS_INMOBI;

	public static bool DEBUG_VIDEOADS_PROVIDERS_CHARTBOOST;

	public static bool DEBUG_VIDEOADS_PROVIDERS_SUPERSONIC;

	public static bool DEBUG_VIDEOADS_PROVIDERS_FACEBOOK;

	public static bool DEBUG_VIDEOADS_PROVIDERS_MOBVISTA;

	public static bool DEBUG_VIDEOADS_PROVIDERS_SUPER_AWESOME;

	public static bool DEBUG_USE_CELEBRATION_TESTER;

	public static bool DEBUG_USE_EVENT_TESTER;

	public static bool DEBUG_SHOW_PERFORMANCE_INFO;

	public static bool DEBUG_USE_TIMESCALE_PAUSE_BUTTON;

	public static bool DEBUG_ENABLE_SALES;

	public static bool DEBUG_ENABLE_HOLIDAY_SALES;

	public static bool DEBUG_ENABLE_NEW_YEAR_SALES;

	public static bool DEBUG_ENABLE_BLACK_FRIDAY_SALES;

	public static bool DEBUG_DISABLE_NOTIFICATION_REQUEST;

	public static bool DEBUG_TEST_FPS_SPIKES;

	public static bool DEBUG_USE_DEBUG_AD_PROVIDER;

	public static bool DEBUG_PROMO_CODE_SAVE_DISABLE;

	public static bool DEBUG_PROMO_CODE_ID_SAVE_DISABLE;

	public static bool DEBUG_ENABLE_BOARD_BUNDLE;

	public static bool DEBUG_AD_SYSTEM_SINGLE_IMPRESSION;

	public static bool DEBUG_IGNORE_PROMOTION_EXPIRATION;

	public static readonly bool DEBUG_FORCE_SPECIFIC_LOCALE;

	public const string DEBUG_FORCED_LOCALE = "pt-BR";

	public static bool DEBUG_ENABLE_LOADING_DELAY;

	public const float DEBUG_LOADING_DELAY_SECONDS = 0.5f;

	public static bool DEBUG_USE_DEBUG_LOGS_INSTEAD_OF_FLURRY;

	public static bool DEBUG_FACEBOOK_SESSION_WARNINGS;

	public static bool DEBUG_DEVICE_UTILITY_WARNINGS;

	public static bool DEBUG_STRINGS_CLASS_WARNINGS;

	public static bool DEBUG_SHADERS;

	public static bool DEBUG_CHARACTER_INVINCIBLE;

	public static bool DEBUG_CHARACTER_MOVE_THROUGH_COLLIDERS;

	public static bool DEBUG_LIMITED_CHARACTER_POPUP;

	public static bool DEBUG_LIMITED_CHARACTER_POPUP_IGNORE_EXPIRE;

	public static bool DEBUG_LIMITED_BOARD_POPUP;

	public static bool DEBUG_LIMITED_BOARD_POPUP_IGNORE_EXPIRE;

	public static bool DEBUG_FIRST_PURCHASE_BONUS;

	public static bool DEBUG_ENABLE_WELCOME_PACK;

	public static int DEBUG_WELCOME_PACK_ABTEST_DEFAULT_PAYLOAD;

	public static bool DEBUG_ENABLE_GET_2_KEYS;

	public static int DEBUG_INTRO_VIDEO_AD_PRIZE_INDEX;

	public static int DEBUG_RANDOM_VIDEO_AD_PRIZE_INDEX;

	public static int DEBUG_RANDOM_VIDEO_AD_PRIZE_SEED;

	public static VideoAdPrizeType DEBUG_VIDEO_AD_PRIZE_TYPE;

	public static bool DEBUG_ARE_NOTIFICATIONS_ENABLED;

	public static bool DEBUG_SHOW_HOVERBOARD_CLICK_ANIMATION_EACH_RUN;

	public static bool DEBUG_TEMPERATURE_METRIC_DISABLED;

	public static bool DEBUG_BILLBOARDS_IMPVIZ_ENABLED;

	public static bool DEBUG_ONLINE_SAVE_PEEK_ENABLED;

	public static bool DEBUG_WELCOME_BACK_REWARD_POPUP_ENABLED;

	public static WelcomeBackRewardPopup.PopupState DEBUG_WELCOME_BACK_REWARD_DEBUG_STATE;

	public static CelebrationRewardType DEBUG_WELCOME_BACK_REWARD_LOOT_ITEM_TYPE;

	public static UpgradeType DEBUG_WELCOME_BACK_REWARD_LOOT_ITEM_UPGRADE_TYPE;

	public static int DEBUG_WELCOME_BACK_REWARD_LOOT_ITEM_AMOUNT;

	public static readonly bool DEBUG_USE_ENABLE_SS_EVENT_TYPE___SUPER_MYSTERY_BOX;

	public static readonly bool DEBUG_USE_ENABLE_SS_EVENT_TYPE___MYSTERY_POWER_UP;

	public static readonly bool DEBUG_USE_ENABLE_SS_EVENT_TYPE___LETTER_HUNT_CHARACTER;

	public static bool DEBUG_SKIP_DAILY_LETTERS;

	public static readonly bool DEBUG_USE_ENABLE_PLAYER_INFO___IS_ACTIVE_DAILY_LETTER_EVENT;

	public static readonly bool DEBUG_USE_ENABLE_PLAYER_INFO___HAS_DAILY_WORD_TIME_LEFT;

	public static bool DEBUG_USE_DEBUG_DAILYWORD;

	public static readonly bool DEBUG_IS_HOVERBOARD_ALWAYS_REWARDED_FOR_MYSERY_POWERUP;

	public const string OVERRIDEN_ONLINE_SETTINGS_BASE_URL = "http://10.0.0.169/hoodrunner";

	public const string OVERRIDEN_NEW_ONLINE_SETTINGS_BASE_URL = "";

	public const string DEBUG_DAILYWORD = "Day";

	public const LogInState DEBUG_LOGIN_STATE = LogInState.Facebook;

	public static Characters.CharacterId debugLimitedCharacterPopupId;

	public static Boards.BoardId debugLimitedBoardPopupId;

	public const Characters.CharacterId DEBUG_LIMITED_CHARACTER_TYPE = Characters.CharacterId.mumbaiCharacter01;

	public const Boards.BoardId DEBUG_LIMITED_BOARD_TYPE = Boards.BoardId.cherry;

	public const string fakeOnlineSettings = "efe40d19b11ddd485b4188664e9969f4bc89de0d\n[latestversion] 1.7.4\n[latestversion_changelist] \n\n\n* Subway Surfers in the Snow!\n* Limited Holiday character\n* Discover special Boards\n* Receive a free GIFT!\n* Optimized for iPhone 5!\n[in_app_tier_1] 2500\n[in_app_tier_2] 15000\n[in_app_tier_3] -40\n[in_app_tier_4] 250000\n[in_app_tier_5] -30\n[in_app_tier_6] -30\n[in_app_tier_7] -30\n[in_app_tier_8] -30\n[in_app_double_coins] -5\n[discount_end_time] 1496318400\n[videoads_providerlist] vungleclips\n[hoverboard_expiretime_liberty] 23-12-2012 22:00:00\n[hoverboard_starttime_liberty] 20-11-2012 22:00:00\n[character_expiretime_nychar] 23-12-2012 22:00:00\n[character_starttime_nychar] 13-10-2012 22:00:00\n[character_expiretime_elftricky] 23-11-2012 22:00:00\n[character_starttime_elftricky] 23-11-2012 22:00:00\n[enable_local_notifications] true[save_me_locales] en_US;en_UK;[offerwall_number_of_offers] 4[offerwall_session_timeout] 24[offerwall_offers_timeout] 24[offerwall_balance_timeout] 24[offerwal_min_reward_allowed] 10[offerwall_max_reward_allowed] 10000[offerwall_filter_free] true[save_me_locales] all[event_id]1496318400[event_value] 0;0[event_type] CharacterName[event_start] 1404694800[event_end] 1496318400[event_ribbon_text]ad3;3;6[number_of_fails_for_interstitial] 1[interstitials_limit_per_hour] 10[interstitials_limit_per_day] 40[intesrtitials_delay_seconds] 10[keys_rewarded_for_video_ad] 2[sybo_analytics_enabled] true[sybo_analytics_endpoint_baseurl] https://subwaysurf.dev.bladesofbrim.com[sybo_analytics_sampling_threshold] 1[sybo_analytics_max_games_without_flush] 1[sybo_analytics_games_in_session_before_first_flush] 1[home_interstitials_list] supersonic:1_100,inmobi:2_100,chartboost:3_100,supersonic:4_100,facebook:5_100[home_videos_list] supersonic:1_100,adcolony:2_100,tapjoy:3_100,inmobi:4_100,flurry:5_100,chartboost:7_100[default_interstitial_list] supersonic:1_100,inmobi:2_100,chartboost:3_100,supersonic:4_100,facebook:5_100[default_video_list] supersonic:1_100,adcolony:2_100,tapjoy:3_100,inmobi:4_100,flurry:5_100,chartboost:7_100[ad_location_home_videos_enabled] true[ad_location_earn_coins_videos_enabled] true[ad_location_double_up_videos_enabled] true[ad_location_home_interstitials_enabled] true[ad_location_game_over_interstitials_enabled] true";

	public const string FAKE_NEW_ONLINE_SETTINGS = "";

	public const int MAX_MULTIPLIER = 30;

	public const int MAX_RANK = 1;

	public const int BONUS_FACEBOOK = 5000;

	public const int INITIAL_AMOUNT_OF_KEYS = 5;

	public const int MIN_FRIEND_SCORE_REQUEST_INTERVAL = 15;

	public const int GIFT_BREADCRUMBS_TO_SHOW = 30;

	public const string BASE_URL = "http://hoodrunner.kiloo.com";

	public const string URL_FOR_FACEBOOK_POST = "http://redirect.kiloo.com/subwayapp.php";

	public const int PLAYERINFO_REDUNDANT_FILES = 1;

	public const int PLAYERINFO_BACKUP_SLOTS = 5;

	public const int PLAYERINFO_ALTERNATE_REDUNDANT_FILES = 0;

	public const int PLAYERINFO_ALTERNATE_BACKUP_SLOTS = 0;

	public const int DAILY_QUEST_MIN_REQUEST_INTERVAL = 120;

	public const string DAILY_QUEST_SECRET = "aIN0UXP4NNoANVGi5w3raGAFN1n5OLQZFDhwjs6HoX";

	public const string DAILY_QUEST_URL = "http://hoodrunner.kiloo.com/hr_dailyquests2.php";

	private const string DEFAULT_PRIVACY_POLICY_URL = "https://www.kiloogames.com/privacy/subway-surfers/";

	private const string ONLINESETTINGS_PRIVACY_POLICY_KEY = "privacy_policy_url";

	private const string DEFAULT_CONTACT_SUPPORT_URL = "https://www.kiloogames.com/support/subway-surfers/";

	private const string ONLINESETTINGS_CONTACT_SUPPORT_URL_KEY = "contact_support_url";

	private const string DEFAULT_CONTACT_SUPPORT_SHORT_URL = "www.kiloogames.com/support";

	private const string ONLINESETTINGS_CONTACT_SUPPORT_SHORT_URL_KEY = "contact_support_short_url";

	public const int LAYER_2DGUI = 30;

	public const int LAYER_3DGUI = 31;

	public const int LAYER_2DOVERLAY = 28;

	public const int LAYER_3DCLIP = 29;

	public const int LAYER_2DOVERLAY_CLIP = 26;

	public const float BUTTON_TWEEN_DURATION = 0f;

	private static List<AddedAnimationEventInfo> addedAnimEvents;

	public static string RatingURL => null;

	public static string AppStoreURL => null;

	static Globals()
	{
	}

	public static string GetPrivacyPolicyUrl()
	{
		return null;
	}

	public static string GetContactSupportUrl()
	{
		return null;
	}

	public static string GetContactSupportShortUrl()
	{
		return null;
	}

	public static Friend[] GetDebugFriends(int numberOfFriends = 10)
	{
		return null;
	}

	public static LogInState GetLoginState()
	{
		return LogInState.Offline;
	}

	public static Dictionary<T, int> convertStringToEnumIntDictionary<T>(string sourceString)
	{
		return null;
	}

	public static string convertEnumIntDictionaryToString<T>(Dictionary<T, int> sourceDict)
	{
		return null;
	}

	public static Dictionary<T, bool> convertStringToEnumBoolDictionary<T>(string sourceString)
	{
		return null;
	}

	public static string convertEnumBoolDictionaryToString<T>(Dictionary<T, bool> sourceDict)
	{
		return null;
	}

	public static Dictionary<string, string> convertStringToStringStringDictionary(string sourceString)
	{
		return null;
	}

	public static string convertStringStringDictionaryToString(Dictionary<string, string> sourceDict)
	{
		return null;
	}

	public static Dictionary<T, int[]> convertStringToEnumIntArrayDictionary<T>(string sourceString)
	{
		return null;
	}

	public static string convertEnumIntArrayDictionaryToString<T>(Dictionary<T, int[]> sourceDict)
	{
		return null;
	}

	public static int[] convertAllStringToInt(string[] array)
	{
		return null;
	}

	public static bool[] convertAllStringToBool(string[] array)
	{
		return null;
	}

	public static string[] convertAllIntToString(int[] array)
	{
		return null;
	}

	public static string[] convertAllBoolToString(bool[] array)
	{
		return null;
	}

	public static bool TryAddAnimationEvent(Animation animation, string clipName, AnimationEvent aniEvent)
	{
		return false;
	}

	private static void LogError(string msg, Object context = null)
	{
	}
}
