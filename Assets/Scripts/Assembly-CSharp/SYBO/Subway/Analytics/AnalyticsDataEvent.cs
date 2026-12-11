using System.Collections.Generic;
using Firebase.Analytics;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Analytics
{
	public class AnalyticsDataEvent
	{
		private const string ScreenNumbersSeparator = ",";

		private const char ViewSeparator = '_';

		private const string EventID = "event_id";

		private const string DefaultProduct = "default";

		protected const string Source = "source";

		protected const string Placement = "placement";

		protected const string Screen = "screen";

		protected const string Available = "available";

		protected const string Goal = "goal";

		protected const string GameNumber = "game_no";

		protected const string RunNumber = "run_no";

		protected const string SelectedCity = "selected_city";

		protected const string SeasonId = "season_id";

		protected const string PopupId = "popup_id";

		protected const string ScreenNumber = "screen_no";

		protected const string CurrencyType = "currency_type";

		protected const string CurrentyReceived = "currency_received";

		protected const string CurrencyBalanceAfter = "currency_balance_after";

		protected const string CurrencyBalanceAfterInRun = "currency_balance_after_in_run";

		protected const string SeasonHuntId = "season_hunt_id";

		protected const string SeasonHuntTokensRequired = "tokens_required";

		protected const string SeasonHuntRewardNumber = "reward_no";

		protected const string SeasonHuntTotalTokens = "total_tokens_required";

		protected const string SeasonHuntIsNextRewardTimegated = "next_reward_is_timegated";

		protected const string SeasonHuntIsPremium = "is_premium_track";

		private static readonly string[] AnalyticsDailyVideoAsPlacementID;

		public string Name;

		public List<Parameter> _parameters;

		public AnalyticsDataEvent(string name)
		{
		}

		protected void AddParameter(string key, long value)
		{
		}

		protected void AddParameter(string key, bool value)
		{
		}

		protected void AddParameter(string key, int value)
		{
		}

		protected void AddParameter(string key, int? value)
		{
		}

		protected void AddParameter(string key, float value)
		{
		}

		protected void AddParameter(string key, decimal value)
		{
		}

		protected void AddParameter(string key, double value)
		{
		}

		protected void AddParameter(string key, double? value)
		{
		}

		protected void AddParameter(string key, string value)
		{
		}

		protected void Clear()
		{
		}

		public Parameter[] GetParameters()
		{
			return null;
		}

		protected string GenerateEventId()
		{
			return null;
		}

		public string GetAnalyticsProductTypeDescription(ProductData product)
		{
			return null;
		}

		private bool CheckIfCharacterIsDefault(ProductData product)
		{
			return false;
		}

		private bool CheckIfHoverboardIsDefault(ProductData product)
		{
			return false;
		}

		public string GetCurrencyTypeDescription(CurrencyType type)
		{
			return null;
		}
	}
}
