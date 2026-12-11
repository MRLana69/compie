using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Data.Challenge;

namespace SYBO.Subway.Meta
{
	public interface ISubwayDataProvider
	{
		GeneralData General { get; }

		HuntData Hunts { get; }

		MissionsData Missions { get; }

		LootBoxDataCollection LootBoxes { get; }

		LootTableDataCollection LootTables { get; }

		CharacterDataCollection Characters { get; }

		BoardDataCollection Boards { get; }

		RunConfigurationData RunConfiguration { get; }

		ProductDataCollection Products { get; }

		ShopData Shop { get; }

		SpawnData SpawnData { get; }

		CityDataCollection Cities { get; }

		AchievementDataCollection Achievements { get; }

		TrophyDataCollection TrophySets { get; }

		LiveEventDataCollection LiveEvents { get; }

		TopRunData TopRun { get; }

		LeaderboardsData Leaderboards { get; }

		SchedulerData Scheduler { get; }

		PromotionDataCollection Promotions { get; }

		NotificationsData Notifications { get; }

		AgeGroupsData AgeGroups { get; }

		RewardedPopupDataCollection RewardedPopups { get; }

		AdPlacementsDataCollection AdPlacements { get; }

		ChallengeDataCollection Challenges { get; }

		MailBoxData MailBox { get; }

		PopupData Popups { get; }

		UserIngameCommunicationData IngameCommunication { get; }

		CalendarDataCollection Calendars { get; }

		void RegisterReferences();
	}
}
