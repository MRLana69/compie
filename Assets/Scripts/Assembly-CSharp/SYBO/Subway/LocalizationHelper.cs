using System;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class LocalizationHelper
	{
		private static string[] FakeNames;

		public const string NAMESPACE_CHARACTERS = "characters";

		public const string NAMESPACE_BOARDS = "boards";

		public const string NAMESPACE_CURRENCIES = "currencies";

		public const string NAMESPACE_UI = "ui";

		public const string NAMESPACE_MISSIONS = "missions";

		public const string NAMESPACE_PRODUCTS = "products";

		public const string NAMESPACE_COUNTRIES = "countries";

		public const string NAMESPACE_DAILY_EVENTS = "dailyEvents";

		public const string NAMESPACE_CITIES = "cities";

		public const string NAMESPACE_ACHIEVEMENTS = "achievements";

		public const string NAMESPACE_TROPHIES = "trophies";

		public const string NAMESPACE_NOTIFICATIONS = "notifications";

		public const string NAMESPACE_LOADINGTIPS = "loadingTips";

		public const string NAMESPACE_FTUE_POPUPS = "ftuePopups";

		public const string ENTRY_RUN = "run";

		public const string ENTRY_UI_FLOW = "flow";

		public const string ENTRY_TOPRUN = "toprun";

		public const string ENTRY_END_RUN = "endRun";

		public const string ENTRY_SHORT_TEXTS = "shortTexts";

		public const string ENTRY_LANGUAGE = "languages";

		public const string ENTRY_UI_REWARD_DETAILS = "rewardDetails";

		public const string ENTRY_BOARDS_POWERS = "defaultPowers";

		public const string ENTRY_ACHIEVEMENTS = "achievements";

		public const string ENTRY_STORE = "store";

		public const string ENTRY_NOT_ENOUGH_OTHER_CURRENCY = "noCurrency";

		public const string ENTRY_DROPDOWN = "dropdown";

		public const string ENTRY_COMMON = "common";

		public const string ENTRY_UI_MONTHS = "months";

		public const string ENTRY_WORD_HUNT = "wordHunt";

		public const string ENTRY_SEASON_HUNT = "seasonHunt";

		public const string ENTRY_DAILY_GIFT = "dailyGift";

		public const string ENTRY_SAVE_CONFLICT = "saveConflict";

		public const string ENTRY_DAILY_VIDEO = "dailyVideo";

		public const string ENTRY_CHARACTER_FALLBACK = "characterFallback";

		public const string ENTRY_REVIVE_COMMUNICATION = "reviveCommunication";

		public const string ENTRY_CELEBRATION = "celebration";

		public const string ENTRY_REWARDS = "rewards";

		public const string ENTRY_TOKEN_BOX = "tokenBox";

		public const string ENTRY_COINS = "coins";

		public const string ENTRY_KEYS = "keys";

		public const string ENTRY_HOVERBOARDS = "hoverboards";

		public const string ENTRY_HEADSTARTS = "headStarts";

		public const string ENTRY_SCOREBOOSTERS = "scoreBoosters";

		public const string ENTRY_EVENTCOINS = "eventCoins";

		public const string ENTRY_MONDAY = "mysteryMonday";

		public const string ENTRY_TUESDAY = "terrificTuesday";

		public const string ENTRY_WEDNESDAY = "wildWednesday";

		public const string ENTRY_THURSDAY = "characterThursday";

		public const string ENTRY_FRIDAY = "fabulousFriday";

		public const string ENTRY_WEEKEND = "wordyWeekend";

		public const string ENTRY_PROMOCODES = "promoCodes";

		public const string FIELD_NAME = "name";

		public const string FIELD_TITLE = "title";

		public const string FIELD_DESCRIPTION = "description";

		public const string FIELD_DESCRIPTION_CAP = "Description";

		public const string FIELD_NUMBER_OF_COINS = "getNumCoins";

		public const string FIELD_HEADER = "header";

		public const string FIELD_HEADER_01 = "header_01";

		public const string FIELD_HEADLINE = "headline";

		public const string FIELD_FLAVOUR_TEXT = "flavorText";

		public const string FIELD_FLAVOUR_SUBTEXT = "flavorSubText";

		public const string FIELD_REWARD_TEXT = "rewardText";

		public const string FIELD_REWARD_SUBTITLE = "rewardSubtitle";

		public const string FIELD_UNLOCK_CHARACTER = "unlockCharacter";

		public const string FIELD_CHARACTER_OUTFIT_FORMAT = "characterOutfitFormat";

		public const string FIELD_NAME_IN_GAME = "nameInGame";

		public const string FIELD_TOOLTIP_HEADER = "tooltip_header";

		public const string FIELD_TOOLTIP_BODY = "tooltip_body";

		public const string FIELD_HIGHSCORE = "highScore";

		public const string FIELD_ANONYMOUS = "anonymous";

		public const string FIELD_INACTIVITY = "inactivity";

		public const string FIELD_APP_UPDATE = "appUpdate";

		public const string FIELD_APP_START = "start";

		public const string FIELD_APP_END = "end";

		public const string FIELD_TIP = "tip";

		public const string FIELD_USER = "user";

		public const string FIELD_FULL_NAME = "fullName";

		public const string FIELD_PROMOCODE_ERROR_CONFLICT = "error_409";

		public const string FIELD_PROMOCODE_ERROR_GENERIC = "error_generic";

		public const string FIELD_PROMOCODE_ERROR_EXPIRED = "expired";

		public const string FIELD_PROMOCODE_ERROR_INVALID_PLATFORM = "invalidPlatform";

		public const string FIELD_PROMOCODE_ERROR_SERVER_UNAVAILABLE = "serverUnavailable";

		public const string FIELD_PROMOCODE_ERROR_INVALID_VERSION = "error_generic_alt";

		public const string FIELD_MILESTONE_HEADER = "milestone_01_header";

		public const string FIELD_MILESTONE_DESCRIPTION = "milestone_01_description";

		public const string FIELD_CHALLENGE = "challenge";

		private const string FIELD_LEAVING = "leaving";

		private const string FIELD_LEAVING_EXTERNAL_LINK = "leaveAppExternalLink";

		private const string KeysValue = "currencies.Keys.rewardText";

		private const string CoinsValue = "currencies.Ceys.rewardText";

		private const string CurrencyFormatKKey = "{0}k";

		private const string CurrencyFormatMKey = "{0}m";

		private const string MeKey = "ui.common.me";

		private const string MeFormattedKey = "ui.common.leaderboardMe";

		public static string GetMetaPlayerName(MetaPlayer meta)
		{
			return null;
		}

		private static string GetUsername()
		{
			return null;
		}

		public static string GetCurrencyValue(RewardItemData reward)
		{
			return null;
		}

		public static string GetShortenCurrencyValue(RewardItemData reward)
		{
			return null;
		}

		public static string GetKeysValue(int value)
		{
			return null;
		}

		public static string GetCoinsValue(int value)
		{
			return null;
		}

		public static string ShortenValue(int value)
		{
			return null;
		}

		public static string GetBoardName(string boardId)
		{
			return null;
		}

		public static string GetBoardDescription(string boardId)
		{
			return null;
		}

		public static string GetBoardPowerName(BoardVariationData variationData)
		{
			return null;
		}

		public static string GetBoardAndPowerFormatted(BoardUpgradeIdentifier boardUpgradeIdentifier)
		{
			return null;
		}

		public static string GetBoardPowerName(HoverboardPowerType hoverboardPowerType)
		{
			return null;
		}

		public static string GetCharacterName(string characterId)
		{
			return null;
		}

		public static string GetOutfitName(string characterId, string outfitId)
		{
			return null;
		}

		public static string GetCountryName(string countryID)
		{
			return null;
		}

		public static string GetCityName(string cityID)
		{
			return null;
		}

		public static string GetMissionDescription(MissionEntry activeMission, Color goalColor)
		{
			return null;
		}

		public static string GetUIFlowText(string statusId)
		{
			return null;
		}

		public static string GetUILeavingTitle()
		{
			return null;
		}

		public static string GetUIGenericLeavingText()
		{
			return null;
		}

		public static string GetUILeavingSocialNetwork(string socialNetworkName)
		{
			return null;
		}

		public static string GetShortText(string textId)
		{
			return null;
		}

		public static string GetLanguage(string languageId)
		{
			return null;
		}

		public static string GetCurrencyRewardText(CurrencyType type, int value)
		{
			return null;
		}

		public static string GetReviveBonusName(RewardItemData item)
		{
			return null;
		}

		public static string GetCurrencyRewardName(CurrencyType type)
		{
			return null;
		}

		public static string GetCurrencyRewardText(CurrencyType type, string value)
		{
			return null;
		}

		public static string GetCurrencyRewardSubtitle(CurrencyType type)
		{
			return null;
		}

		public static string GetTokenCollectToUnlockText(CurrencyType type, int missingTokens, string characterId, string outfitId)
		{
			return null;
		}

		public static string GetCharacterOutfitUnlockedText(string characterId, string outfitId)
		{
			return null;
		}

		public static string GetCharacterOutfitFormat()
		{
			return null;
		}

		public static string GetCurrencyNameKey(CurrencyType type)
		{
			return null;
		}

		public static string GetCurrencyName(CurrencyType type)
		{
			return null;
		}

		public static string GetEventHeadlineKey(string eventId)
		{
			return null;
		}

		public static string GetEventDescriptionKey(string eventId)
		{
			return null;
		}

		public static string GetEventFullNameKey(string eventId)
		{
			return null;
		}

		private static string GetHoverboardPowerEntry(HoverboardPowerType powerType)
		{
			return null;
		}

		private static string GetWeekDayEntry(DayOfWeek day)
		{
			return null;
		}

		public static string GetAchievementTitle(string titleId)
		{
			return null;
		}

		public static string GetAchievementDescription(string descriptionId)
		{
			return null;
		}

		public static string GetAchievementTierName(string tier)
		{
			return null;
		}

		public static string GetTrophyName(string id)
		{
			return null;
		}

		public static string GetStoreText(string id)
		{
			return null;
		}

		public static string GetNotEnoughOtherCurrencyText(string id)
		{
			return null;
		}

		public static string GetUIDropdownText(string id)
		{
			return null;
		}

		public static string GetCommonText(string id)
		{
			return null;
		}

		public static string GetMonthText(int month)
		{
			return null;
		}

		public static string GetNotificationTitle()
		{
			return null;
		}

		public static string GetNotificationBodyWordHunt(string user, RewardItemData reward)
		{
			return null;
		}

		public static string GetNotificationBodyTopRun(string user)
		{
			return null;
		}

		public static string GetNotificationBodyDailyGift(string user)
		{
			return null;
		}

		public static string GetNotificationBodyDailyVideo(string user)
		{
			return null;
		}

		public static string GetNotificationBodyInactivity()
		{
			return null;
		}

		public static string GetNotificationBodySeasonHuntStart()
		{
			return null;
		}

		public static string GetNotificationBodySeasonHuntEnd(int tokensLeft)
		{
			return null;
		}

		public static string GetNotificationRewardDescription(RewardItemData reward)
		{
			return null;
		}

		public static string GetLootBoxDescription(string id)
		{
			return null;
		}

		public static string GetNotificationFallBackString()
		{
			return null;
		}

		public static (string, string) GetLoadingTip(int tipNumber)
		{
			return default;
		}

		public static bool IsLoadingTip(string key)
		{
			return false;
		}

		public static string GetStringWithFallback(string key, string fallback = "")
		{
			return null;
		}

		public static string GetFtueText(string entry, string id)
		{
			return null;
		}

		public static string GetScoreMultiplierHeaderText(ScoreMultiplierType type)
		{
			return null;
		}

		public static string GetScoreMultiplierSubtitleText(ScoreMultiplierType type)
		{
			return null;
		}

		public static string GetScoreMultiplierDescriptionText(ScoreMultiplierType type, int value)
		{
			return null;
		}

		public static string GetCelebrationKey(string id)
		{
			return null;
		}

		public static string GetChallengeKey(string challengeID, string id)
		{
			return null;
		}

		public static string GetGenericChallengeText(string id)
		{
			return null;
		}

		public static string GetChallengeKindText(ChallengeKind kind, string id)
		{
			return null;
		}

		public static string GetChallengeLockedText(ChallengeKind kind, string challengeID, string id)
		{
			return null;
		}

		public static string GetChallengeDropdownKey(ChallengeKind kind, string challengeID)
		{
			return null;
		}

		public static string GetReviveCommunicationKey(string id)
		{
			return null;
		}

		public static string GetReviveCommunicationDescription(string challengeID)
		{
			return null;
		}

		public static string GetMilestoneTopRunKey()
		{
			return null;
		}

		public static string GetMilestoneLeaderboardKey()
		{
			return null;
		}

		public static string GetMilestoneChallengeKey()
		{
			return null;
		}

		public static string GetReviveBonusTooltipHeader(RewardItemData reward)
		{
			return null;
		}

		public static string GetReviveBonusTooltipBody(RewardItemData reward)
		{
			return null;
		}
	}
}
