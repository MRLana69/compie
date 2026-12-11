using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Info
{
	public static class AgeRestriction
	{
		private const string ONLINESETTINGS_AGE_RESTRICTION_THRESHOLD_KEY = "age_restriction_threshold";

		private const string ONLINESETTINGS_AGE_RESTRICTION_VERSION_KEY = "age_restriction_version";

		private const string ONLINESETTINGS_AGE_RESTRICTION_GLOBAL_DEFAULT_KEY = "age_restriction_global_default";

		private const int AGE_RESTRICTION_GLOBAL_THRESHOLD_DEFAULT = 13;

		private const int AGE_RESTRICTION_VERSION_DEFAULT = 0;

		private static bool _appRefreshWasRestricted;

		private static readonly string CACHED_COUNTRY_CODE;

		private static readonly Dictionary<string, int> DEFAULT_COUNTRY_CODE_RESTRICTIONS;

		[CompilerGenerated]
		private static Action m_restrictionChanged;

		public static bool isRestricted => false;

		public static bool waitForAgeRestriction => false;

		public static bool shouldDisplayPopup => false;

		public static bool shouldShowBehaviouralAdsConsentPopup => false;

		public static bool countryCodeRestricted { get; private set; }

		public static event Action restrictionChanged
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

		static AgeRestriction()
		{
		}

		private static void OnlineSettingsDownloaded()
		{
		}

		private static bool IsCountryRestricted()
		{
			return false;
		}

		private static bool HasValidData()
		{
			return false;
		}

		private static void LogBirthdayChanged()
		{
		}

		private static bool IsConsentGiven()
		{
			return false;
		}

		public static void RegisterConsent(bool given)
		{
		}

		private static bool IsAgeRestricted()
		{
			return false;
		}

		private static int GetUserAge()
		{
			return 0;
		}

		private static int GetAgeThreshold()
		{
			return 0;
		}

		public static void RegisterUserBirthday(DateTime birthday)
		{
		}

		private static void FireRestrictionChangedEvent()
		{
		}

		public static DateTime GetUserBirthday()
		{
			return default;
		}

		private static void Log(string msg)
		{
		}
	}
}
