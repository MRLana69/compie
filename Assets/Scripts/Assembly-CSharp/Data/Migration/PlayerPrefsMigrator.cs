namespace Data.Migration
{
	public class PlayerPrefsMigrator
	{
		private const int MIGRATE_VERSION = 1;

		private const string OPTION_SFX_KEY = "OPTION_SFX";

		private const string OPTION_MUSIC_KEY = "OPTION_MUSIC";

		private const string OPTION_TOPRUNCHALLENGERS_KEY = "OPTION_TOPRUNCHALLENGERS";

		private const string OPTION_REMINDER_DEFAULT_OFF_KEY = "OPTION_REMINDER_WITH_DEFAULT_OFF";

		private const string OPTION_REMINDER_PREFERENCE_KEY = "OPTION_REMINDER_PREFERENCE";

		private const string HAS_LOGGED_GAMECENTER_LOGIN_KEY = "flurry_has_logged_gc";

		private const string HAS_LOGGED_FACEBOOK_LOGIN_KEY = "flurry_has_logged_fb";

		private const string HAS_LOGGED_DAILY_EVENT_SOCIAL_PREFIX = "socflurdaily";

		private const string AWARD_ISNEW_KEY_PREFIX = "isAwardNew";

		private const string AWARD_HASPAYED_OUT_KEY_PREFIX = "hasPayed";

		private const string AWARDS_FIRST_LOADED_KEY = "awardsFirstLoaded";

		private const string KEY_FIRST_TIME_RUN = "SetShouldShowPopupToFalse";

		private const string BREADCRUMBS_KEY = "breadcrumbs";

		private const string LAST_EVENT_TYPE_SHOWN_KEY = "lastEventTypeShown";

		private const string LAST_EVENT_SHOWN_TIMESTAMP_KEY = "lastEventShownTimestamp";

		private const string LAST_SEEN_BUNDLE_VERSION_KEY = "lastSeenBundleVersionKey";

		private const string PrefsKeyPersistedSessionEventNumber = "SessionEventNumber";

		private static string _lastKeyRead;

		public static void ResetMigratedVersion()
		{
		}

		public static void Migrate()
		{
		}

		public static bool HasPlayerPrefsKey(string key)
		{
			return false;
		}

		public static bool CanMigrate()
		{
			return false;
		}

		public static void TryCleanPlayerPrefsKeys()
		{
		}
	}
}
