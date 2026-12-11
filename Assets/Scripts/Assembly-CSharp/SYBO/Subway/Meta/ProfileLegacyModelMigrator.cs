using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyModelMigrator
	{
		private const string LastUnlockedTierSeen = "SeasonHunt.LastUnlockedTierSeen";

		private int _lastSeasonTokenTierSeen;

		public ProfileModel From(ProfileLegacy legacyProfile)
		{
			return null;
		}

		public ProfileModel From(ProfileLegacyState legacyState)
		{
			return null;
		}

		private void Populate(ProfileModel profile, ProfileLegacyState legacyState)
		{
		}

		public DataConsentModel From(ProfileLegacyDataConsent legacyDataConsent)
		{
			return null;
		}

		public WalletModel From(ProfileLegacyWallet legacyWallet)
		{
			return null;
		}

		public BoardsInventoryModel From(ProfileLegacyBoardsInventory legacyInventory)
		{
			return null;
		}

		public CharactersInventoryModel From(ProfileLegacyCharactersInventory legacyInventory)
		{
			return null;
		}

		public MissionsModel From(ProfileLegacyMissions legacyMissions)
		{
			return null;
		}

		public TopRunModel From(ProfileLegacyTopRun legacyTopRun)
		{
			return null;
		}

		public SeasonHuntModel From(ProfileLegacySeasonHunt legacySeasonHunt)
		{
			return null;
		}

		public List<SeasonHuntRewardState> From(List<SeasonHuntRewardStateV1> legacySeasonHuntRewards)
		{
			return null;
		}

		public WordHuntModel From(ProfileLegacyWordHunt legacyWordHunt)
		{
			return null;
		}

		public CharacterHuntModel From(ProfileLegacyCharacterHunt legacyCharacterHunt)
		{
			return null;
		}

		public TutorialModel From(ProfileLegacyTutorial legacyTutorial)
		{
			return null;
		}

		public RateAppModel From(ProfileLegacyRateApp legacyRateApp)
		{
			return null;
		}

		public AdPlacementsModel From(ProfileLegacyAdPlacement legacyAdPlacement)
		{
			return null;
		}

		public RewardedPopupModel From(ProfileLegacyRewardedPopup legacyRewardedPopup)
		{
			return null;
		}

		public ShopModel From(ProfileLegacyFreeContent legacyFreeContent)
		{
			return null;
		}

		public UpgradesModel From(ProfileLegacyUpgrades legacyUpgrades)
		{
			return null;
		}

		public InGameNotificationsModel From(ProfileLegacyBreadcrumbNotifications legacyBreadcrumbNotifications)
		{
			return null;
		}

		private List<InGameNotificationInstance> ToList(List<ProfileLegacyBreadcrumbNotification> currentNotifications)
		{
			return null;
		}

		private InGameNotificationInstance From(ProfileLegacyBreadcrumbNotification legacyBreadcrumbNotification)
		{
			return null;
		}

		public AchievementsModel From(ProfileLegacyAchievements legacyAchievements)
		{
			return null;
		}

		private List<AchievementState> ToList(List<ProfileLegacyAchievementState> achievements, Dictionary<int, string> map)
		{
			return null;
		}

		public TrophiesModel FromAchievements(ProfileLegacyAchievements legacyAchievements)
		{
			return null;
		}
	}
}
