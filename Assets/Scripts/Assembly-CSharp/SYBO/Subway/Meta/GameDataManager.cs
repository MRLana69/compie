using System;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Services;

namespace SYBO.Subway.Meta
{
	public class GameDataManager
	{
		private static GameDataManager _instance;

		public Action OnGameDataProcessed;

		private ISubwayDataProvider _dataObject;

		public static GameDataManager Instance => null;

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

		public PopupData Popups => null;

		public UserIngameCommunicationData IngameCommunication => null;

		public CalendarDataCollection Calendars => null;

		public string GamedataHash { get; private set; }

		public bool IsRemoteGamedata { get; private set; }

		public ISubwayDataProvider DataObject => null;

		public GameDataReferenceGroup[] GamedataReferences { get; set; }

		public bool HasDataObject => false;

		public static void Free()
		{
		}

		public void SetDataObject(ISubwayDataProvider dataObject, string dataHash, bool isRemoteData)
		{
		}
	}
}
