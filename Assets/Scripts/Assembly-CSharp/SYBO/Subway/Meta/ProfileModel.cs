using System.Collections.Generic;
using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	public class ProfileModel
	{
		public WalletModel Wallet;

		public DataConsentModel DataConsent;

		public SettingsModel Settings;

		public UserStatsModel Stats;

		public IdentityModel Identity;

		public BoardsInventoryModel Boards;

		public CharactersInventoryModel Characters;

		public MissionsModel Missions;

		public AchievementsModel Achievements;

		public TrophiesModel Trophies;

		public TopRunModel TopRun;

		public ChallengeModel Challenge;

		public SeasonHuntModel SeasonHunt;

		public WordHuntModel WordHunt;

		public CharacterHuntModel CharacterHunt;

		public TutorialModel Tutorial;

		public InGameNotificationsModel InGameNotifications;

		public RateAppModel RateApp;

		public AdPlacementsModel AdPlacement;

		public RewardedPopupModel RewardedPopups;

		public UISeenModel UISeen;

		public ShopModel Shop;

		public UpgradesModel Upgrades;

		public CloudSyncModel CloudSync;

		public WalletOnRunModel WalletOnRun;

		public CalendarModel Calendar;

		public LootRolledModel LootRolled;

		public List<ModelBase> Models => null;

		public void ApplyOnRunWallet()
		{
		}

		public bool IsPayee()
		{
			return false;
		}

		public bool AllowsSocialRewards()
		{
			return false;
		}

		public void ConsumeExpirable()
		{
		}
	}
}
