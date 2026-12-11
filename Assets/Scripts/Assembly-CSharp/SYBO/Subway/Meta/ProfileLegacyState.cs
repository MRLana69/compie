using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyState
	{
		public string Hash;

		[DataMember]
		public ProfileLegacyWallet Wallet;

		[DataMember]
		public Dictionary<CurrencyType, bool> CurrencyAllowedInRun;

		[DataMember]
		public Dictionary<string, int> LootBoxesOpened;

		[DataMember]
		public List<string> OwnedOnlyBuyOnceProducts;

		[DataMember]
		public int TotalRuns;

		[DataMember]
		public int TotalIAPs;

		[DataMember]
		public float TotalTimeInRuns;

		[DataMember]
		public long Highscore;

		[DataMember]
		public bool IsFirstWelcome;

		[DataMember]
		public string ProfileID;

		[DataMember]
		public DateTime CreationDate;

		[DataMember]
		public string Device;

		[DataMember]
		public List<string> FTUEPopupsSeen;

		[DataMember]
		public DateTime UpdateViewLastSeen;

		[DataMember]
		public Dictionary<string, int> FriendRuns;

		[DataMember]
		public ProfileLegacyBoardsInventory BoardInventoryInfo;

		[DataMember]
		public ProfileLegacyCharactersInventory CharactersInventoryInfo;

		[DataMember]
		public ProfileLegacyMissions MissionsInfo;

		[DataMember]
		public ProfileLegacyAchievements AchievementInfo;

		[DataMember]
		public ProfileLegacyTopRun TopRunInfo;

		[DataMember]
		public ProfileLegacySeasonHunt SeasonHuntInfo;

		[DataMember]
		public ProfileLegacyWordHunt WordHuntInfo;

		[DataMember]
		public ProfileLegacyCharacterHunt CharacterHuntInfo;

		[DataMember]
		public ProfileLegacyTutorial TutorialInfo;

		[DataMember]
		public ProfileLegacyBreadcrumbNotifications BreadcrumbsNotificationsInfo;

		[DataMember]
		public ProfileLegacyRateApp RateAppInfo;

		[DataMember]
		public ProfileLegacyAdPlacement AdPlacementInfo;

		[DataMember]
		public ProfileLegacyRewardedPopup RewardedPopupInfo;

		[DataMember]
		public ProfileLegacyFreeContent FreeContentInfo;

		[DataMember]
		public ProfileLegacyUpgrades UpgradesInfo;

		[DataMember]
		public ProfileLegacyRevive ReviveInfo;
	}
}
