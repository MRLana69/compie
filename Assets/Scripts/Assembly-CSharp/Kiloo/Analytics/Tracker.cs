using System;
using UnityEngine;

namespace Kiloo.Analytics
{
	internal static class Tracker
	{
		internal const string EVENT_NAME_RUN_ENDED = "run_ended";

		internal const string PARAMETER_RUN_LENGTH = "len_sec";

		internal const string PARAMETER_SAVE_ME_COUNT_IN_RUN = "save_count";

		internal const string PARAMETER_RUN_LENGTH_UNTIL_FIRST_SAVE_ME = "len_save";

		internal const string PARAMETER_BASE_MULTIPLIER_START_OF_RUN = "multiply";

		internal const string PARAMETER_HOVERBOARD_COUNT_IN_RUN = "hovb_count";

		internal const string PARAMETER_RUN_WAS_ABORTED = "aborted";

		internal const string PARAMETER_MYSTERY_BOXES_COLLECTED_IN_RUN = "MB_cnt";

		internal const string PARAMETER_FIRST_MYSTERY_BOX_COLLECTED_IN_RUN = "MB1_sec";

		internal const string PARAMETER_DAILY_LETTERS_COLLECTED_IN_RUN = "d_let_cnt";

		internal const string PARAMETER_CHARACTER_LETTERS_COLLECTED_IN_RUN = "c_let_cnt";

		private const string EVENT_NAME_STATIC_DATA = "static";

		private const string PARAMETER_DATA_INSTALL_DATE = "inst_date";

		private const string PARAMETER_DATA_FLURRY_ID = "flurry";

		private const string EVENT_NAME_DAILY_DATA = "daily";

		private const string PARAMETER_DEVICE_LOCALE = "locale";

		private const string EVENT_NAME_MADE_ONE_PURCHASE = "one_iap";

		private const string EVENT_NAME_IN_APP_PURCHASE = "iap_val";

		private const string PARAMETER_IAP_PRODUCT_ID = "pid";

		private const string PARAMETER_IAP_PRODUCT_LOCALIZED_PRICE = "loc_price";

		private const string PARAMETER_IAP_INSTALL_DATE = "inst_date";

		private const string EVENT_NAME_ABTEST_DAILY_REPORT = "abtest_day";

		private const string PARAMETER_ABTEST_IDENTIFIER = "id";

		private const string PARAMETER_ABTEST_PAYLOAD = "pl";

		private const string EVENT_NAME_SYBO_USER_ID = "sybo_id";

		private const string PARAMETER_SYBO_USER_ID = "uid";

		private const string EVENT_NAME_PLAYER_BIRTHDAY = "bday";

		private const string PARAMETER_PLAYER_BIRTHDAY_YEAR = "year";

		private const string PARAMETER_PLAYER_BIRTHDAY_MONTH = "month";

		private const string EVENT_NAME_CONSENT_GIVEN = "cons_give";

		private const string EVENT_NAME_CONSENT_WITHDRAWN = "cons_with";

		private const string PARAMETER_CONSENT_RESULT = "res";

		private const string EVENT_NAME_CONSENT_PRIVACY_POLICY_LINK_OPENED = "cons_privacy";

		private static Event GetStaticData()
		{
			return null;
		}

		private static Event GetDailyData()
		{
			return null;
		}

		private static Event GetSyboUserId()
		{
			return null;
		}

		private static Event GetSingleValidPurchase()
		{
			return null;
		}

		private static Event GetValidInAppPurchase(string productId)
		{
			return null;
		}

		private static Event GetPlayerBirthday()
		{
			return null;
		}

		private static Event GetConsentGivenEvent()
		{
			return null;
		}

		private static Event GetConsentWithdrawnEvent(string result)
		{
			return null;
		}

		private static Event GetConsentPrivacyLinkClickedEvent()
		{
			return null;
		}

		private static Event GetABTestDailyReportValue(string identifier)
		{
			return null;
		}

		public static void CreateEvent(EventType eventType, Action<Event> onLogReady, string extra = null)
		{
		}

		private static bool IsDateToday(DateTime lastDate)
		{
			return false;
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
