using System;
using System.Collections.Generic;
using Kiloo.Common.Ads;
using TopRun.Internal;
using UI.Screens.StoreScreenInternal;

namespace Data.Save.Internal
{
	public class LocalData : DiskData
	{
		public bool hasMigratedPlayerInfo;

		public int migratedPlayerPrefsVersion;

		public DateTime scheduledFirstInterstitialShowTime;

		public Dictionary<string, string> lastShowedProviders;

		public Dictionary<AdType, string> lastShowedCacheSlotIDs;

		public int missionsVersion;

		public int syboAnalyticsGamesSinceFlush;

		public string syboAnalyticsPreviousClientVersion;

		public string syboAnalyticsOperatingSystem;

		public string syboAnalyticsDeviceID;

		public string syboAnalyticsOSLanguage;

		public DeviceInfo.PerformanceLevel syboAnalyticsPerformanceLevel;

		public int syboAnalyticsGpuScore;

		public string syboAnalyticsOnlineSettingsLocale;

		public Dictionary<string, string> syboAnalyticsPendingOfferRewardToOfferIdMap;

		public string syboAnalyticsUserId;

		public DateTime lastKnownServerTime;

		public DateTime serverTimeWhenWentOffline;

		public bool isOffline;

		public string lastVersionRated;

		public DateTime lastTimeAppWasUpdatedOrInstalled;

		public bool cloudSaveEnabled;

		public DateTime latestSuccessfulCloudSaveSyncTime;

		public DateTime lastCloudSaveReminderShownTime;

		public bool cloudSaveEverEnabled;

		public bool wereNotificationsEnabled;

		public bool hasCloudSaveCelebrationBeenShown;

		public bool hasCloudSaveSuccessfullyPeeked;

		public bool cloudSaveEnabledByPeekRoutine;

		public int introductionPopupShownCount;

		public int nativeLoginCanceledVersion;

		public StoreEventFillerDealSaveData currentStoreFillerDeal;

		public bool allAssetBundlesDownloaded;

		public int latestAvailableAssetBundlesVersion;

		public int lastWeekMedalWasShown;

		public PlayerIdsData playerIdsData;

		public RanksData ranksData;

		public int numberOfRunsSinceLastGuideline;

		public DateTime lastShownCloudSaveIntroduction;

		public bool cloudSaveOptedOut;

		public override void Obfuscate()
		{
		}

		public override void Deobfuscate()
		{
		}
	}
}
