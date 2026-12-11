using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway.Meta.Data
{
	public class SubwayGameData : ISubwayDataProvider
	{
		[SerializeField]
		private GeneralData _general;

		[SerializeField]
		private HuntData _hunts;

		[SerializeField]
		private MissionsData _missions;

		[SerializeField]
		private LootBoxDataCollection _lootBoxes;

		[SerializeField]
		private LootTableDataCollection _lootTables;

		[SerializeField]
		private CharacterDataCollection _characters;

		[SerializeField]
		private BoardDataCollection _boards;

		[SerializeField]
		private RunConfigurationData _runConfiguration;

		[SerializeField]
		private ProductDataCollection _products;

		[SerializeField]
		private ShopData _shop;

		[SerializeField]
		private SpawnData _spawnData;

		[SerializeField]
		private CityDataCollection _cities;

		[SerializeField]
		private AchievementDataCollection _achievements;

		[SerializeField]
		private TrophyDataCollection _trophySets;

		[SerializeField]
		private LiveEventDataCollection _liveEvents;

		[SerializeField]
		private TopRunData _topRun;

		[SerializeField]
		private LeaderboardsData _leaderboards;

		[SerializeField]
		private SchedulerData _scheduler;

		[SerializeField]
		private PromotionDataCollection _promotions;

		[SerializeField]
		private NotificationsData _notifications;

		[SerializeField]
		private AgeGroupsData _ageGroups;

		[SerializeField]
		private RewardedPopupDataCollection _rewardedPopups;

		[SerializeField]
		private AdPlacementsDataCollection _adPlacements;

		[SerializeField]
		private ChallengeDataCollection _challenges;

		[SerializeField]
		private MailBoxData _mailBox;

		[SerializeField]
		private PopupData _popups;

		[SerializeField]
		private UserIngameCommunicationData _communicationData;

		[SerializeField]
		private CalendarDataCollection _calendars;

		public GeneralData General => null;

		public HuntData Hunts => null;

		public MissionsData Missions => null;

		public LootBoxDataCollection LootBoxes => null;

		public LootTableDataCollection LootTables => null;

		public CharacterDataCollection Characters => null;

		public BoardDataCollection Boards => null;

		public RunConfigurationData RunConfiguration => null;

		public ProductDataCollection Products => null;

		public ShopData Shop => null;

		public SpawnData SpawnData => null;

		public CityDataCollection Cities => null;

		public AchievementDataCollection Achievements => null;

		public TrophyDataCollection TrophySets => null;

		public LiveEventDataCollection LiveEvents => null;

		public TopRunData TopRun => null;

		public LeaderboardsData Leaderboards => null;

		public SchedulerData Scheduler => null;

		public PromotionDataCollection Promotions => null;

		public NotificationsData Notifications => null;

		public AgeGroupsData AgeGroups => null;

		public RewardedPopupDataCollection RewardedPopups => null;

		public AdPlacementsDataCollection AdPlacements => null;

		public ChallengeDataCollection Challenges => null;

		public MailBoxData MailBox => null;

		public UserIngameCommunicationData IngameCommunication => null;

		public PopupData Popups => null;

		public CalendarDataCollection Calendars => null;

		public void RegisterReferences()
		{
		}

		public bool HasNullData()
		{
			return false;
		}
	}
}
