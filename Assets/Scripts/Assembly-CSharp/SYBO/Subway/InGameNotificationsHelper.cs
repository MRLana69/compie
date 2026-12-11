using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public static class InGameNotificationsHelper
	{
		private const string Separator = ".";

		private const string CategoryHunts = "hunts";

		private const string CategoryCharacters = "me.characters";

		private const string CategoryCharactersMain = "me.charactersMain";

		private const string CategoryBoards = "me.boards";

		private const string CategoryBoardsMain = "me.boardsMain";

		public const string CategoryOffers = "shop.offers";

		public const string CategoryShop = "shop.store";

		private const string CategoryTopRun = "topRun";

		public const string CategoryAchievements = "quests.achievements";

		public const string CategoryMissions = "quests.missions";

		private const string CategorySeasonHunt = "hunts.season";

		private const string CategoryInbox = "inbox";

		private const string CategoryMain = "main";

		private const string CategoryChallenge = "challenge";

		private const string CategoryCalendar = "calendar";

		private const string NodeFreeLootbox = "freeLootbox";

		private const string NodeFreeTokenboxGift = "freeTokenboxGift";

		private const string NodeFreeWeeklyFacebookGift = "weeklyFacebookGift";

		private const string NodeAction = "action";

		private const string NodeSeasonHunt = "season";

		private const string NodeCoinOrKeySale = "coinOrKeySale";

		private const string NodeLeaderboards = "leaderboards";

		private const string NodeUnclaimedReward = "reward";

		private const string NodeUnclaimedMegaReward = "megaReward";

		private const string NodeMail = "mail";

		private const string NodeNewChallenge = "newChallenge";

		private const string NodeNewChallengeAccess = "newChallengeAccess";

		private const string NodeNewDailyEvent = "newDailyEvent";

		private const string NodeFTUE = "nodeFTUE";

		private const string NodeNewMissionSetMultiplier = "nodeNewMissionSetMultiplier";

		private const string NodeMissionCompleted = "missionCompleted";

		public static string MissionCompletedNotification(int index)
		{
			return null;
		}

		public static string CharacterNotification(string characterId)
		{
			return null;
		}

		public static string OutfitNotification(CharacterOutfitIdentifier characterOutfitId)
		{
			return null;
		}

		public static string OutfitNotification(string characterId, string outfitId)
		{
			return null;
		}

		public static string BoardNotification(string boardId)
		{
			return null;
		}

		public static string BoardUpgradeNotification(BoardUpgradeIdentifier boardUpgradeId)
		{
			return null;
		}

		public static string BoardUpgradeNotification(string boardId, string upgradeId)
		{
			return null;
		}

		public static string OffersFreeNonConsumable(string productId)
		{
			return null;
		}

		public static string ShopNotification(string elementId)
		{
			return null;
		}

		public static string StoreLimitedTimeProducts(string elementId)
		{
			return null;
		}

		public static string FreeLootboxNotification()
		{
			return null;
		}

		public static string SeasonHuntRewardNotification(int tier)
		{
			return null;
		}

		public static string NewDailyEventNotification()
		{
			return null;
		}

		public static string NewChallengeNotification()
		{
			return null;
		}

		public static string NewChallengeAccessNotification(string challengeID)
		{
			return null;
		}

		public static string ChallengeActionPath(string challengeID)
		{
			return null;
		}

		public static string CalendarDailyGiftUnclaimed()
		{
			return null;
		}

		public static string CalendarMegaRewardUnclaimed()
		{
			return null;
		}

		public static string CharactersPath()
		{
			return null;
		}

		public static string BoardsPath()
		{
			return null;
		}

		public static string CoinOrKeySaleNotification()
		{
			return null;
		}

		public static string TopRunUnclaimedReward()
		{
			return null;
		}

		public static string FreeTokenBoxGift()
		{
			return null;
		}

		public static string FreeTokenBoxMain()
		{
			return null;
		}

		public static string WeeklyFacebookGift()
		{
			return null;
		}

		public static string MeCharactersMainPath()
		{
			return null;
		}

		public static string MeBoardsMainPath()
		{
			return null;
		}

		public static string AchievementNotification(string id)
		{
			return null;
		}

		public static string NotificationFTUE(string notificationPath)
		{
			return null;
		}

		public static bool IsAchievementNotificationPath(string path)
		{
			return false;
		}

		public static bool IsSeasonHuntNotificationPath(string path)
		{
			return false;
		}

		public static bool IsMailNotificationPath(string path)
		{
			return false;
		}

		public static bool IsCharactersNotificationPath(string path)
		{
			return false;
		}

		public static bool IsBoardsNotificationPath(string path)
		{
			return false;
		}

		public static bool IsStoreNotificationPath(string path)
		{
			return false;
		}

		public static bool IsChallengeNotificationPath(string path)
		{
			return false;
		}

		public static string BuildNotificationPath(params string[] elements)
		{
			return null;
		}

		public static string MailNotificationPath(int count)
		{
			return null;
		}

		public static string GetRelativePath(string fullPath, string nodePath)
		{
			return null;
		}
	}
}
