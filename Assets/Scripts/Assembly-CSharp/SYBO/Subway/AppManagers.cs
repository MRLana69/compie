using SYBO.Subway.Analytics;
using SYBO.Subway.AssetManagement;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.CoreRunner;
using SYBO.Subway.UI;

namespace SYBO.Subway
{
	public class AppManagers
	{
		private static AppManagers _instance;

		private ProfileManager _profiles;

		private MissionsManager _missions;

		private WordHuntManager _wordHunt;

		private CharacterHuntManager _characterHunt;

		private SeasonHuntManager _seasonHunt;

		private ScoreMultiplierManager _scoreMultiplier;

		private InGameNotificationsManager _inGameNotifications;

		private DeviceNotificationsManager _deviceNotifications;

		private AchievementsManager _achievementsManager;

		private SchedulerManager _scheduler;

		private IAPPurchasesManager _IAP;

		private AdPlacementsManager _adPlacements;

		private CoreRunnerManager _coreRunner;

		private AnalyticsManager _analytics;

		private AuthManager _auth;

		private MailBoxManager _mailBox;

		private TopRunManager _topRun;

		private ChallengeManager _challenges;

		private SceneManager _scenes;

		private LocalizationManager _localization;

		private BoardsManager _boards;

		private CharactersManager _characters;

		private PromoCodesManager _promoCodes;

		private DataProtectionManager _dataProtection;

		private LeaderboardsManager _leaderboards;

		private CitiesManager _cities;

		private RewardsManager _rewards;

		private FriendsManager _friends;

		private ShopManager _shop;

		private LiveEventsManager _liveEvents;

		private PowerupsManager _powerups;

		private PopupManager _popups;

		private MutatorManager _mutators;

		private TooltipManager _tooltips;

		private CalendarManager _calendar;

		private SessionManager _session;

		private PickupDecorationManager _pickupDecorations;

		private CrossPromoPopupManager _crossPromotions;

		private AssetManager _assetManager;

		public static AppManagers Instance => null;

		public static ProfileManager Profiles => null;

		public static MissionsManager Missions => null;

		public static WordHuntManager WordHunt => null;

		public static CharacterHuntManager CharacterHunt => null;

		public static SeasonHuntManager SeasonHunt => null;

		public static ScoreMultiplierManager ScoreMultiplier => null;

		public static SchedulerManager Scheduler => null;

		public static PopupManager Popups => null;

		public static AdPlacementsManager AdPlacements => null;

		public static InGameNotificationsManager InGameNotifications => null;

		public static DeviceNotificationsManager DeviceNotifications => null;

		public static AchievementsManager Achievements => null;

		public static CoreRunnerManager CoreRunner => null;

		public static IAPPurchasesManager IAP => null;

		public static AnalyticsManager Analytics => null;

		public static AuthManager Auth => null;

		public static MailBoxManager MailBox => null;

		public static TopRunManager TopRun => null;

		public static ChallengeManager Challenges => null;

		public static SceneManager Scenes => null;

		public static LocalizationManager Localization => null;

		public static BoardsManager Boards => null;

		public static CharactersManager Characters => null;

		public static PromoCodesManager PromoCodes => null;

		public static DataProtectionManager DataProtection => null;

		public static LeaderboardsManager Leaderboards => null;

		public static CitiesManager Cities => null;

		public static FriendsManager Friends => null;

		public static ShopManager Shop => null;

		public static LiveEventsManager LiveEvents => null;

		public static RewardsManager Rewards => null;

		public static MutatorManager Mutators => null;

		public static TooltipManager Tooltips => null;

		public static CalendarManager Calendars => null;

		public static SessionManager Session => null;

		public static PickupDecorationManager PickupDecorations => null;

		public static CrossPromoPopupManager CrossPromotions => null;

		public void Initialize()
		{
		}

		public void Update(float unscaledDeltaTime)
		{
		}
	}
}
