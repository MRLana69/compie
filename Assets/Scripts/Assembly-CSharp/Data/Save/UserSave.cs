using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using InApp;
using Info;
using SYBO.Subway.Info;
using UI.Breadcrumbs;
using UI.Screens.StoreScreenInternal;

namespace Data.Save
{
	public class UserSave : DataManager<UserSave>
	{
		[CompilerGenerated]
		private static Action m_onKnownServerTimeChange;

		public static bool hasMigratedPlayerInfo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int migratedPlayerPrefsVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static DateTime lastKnownServerTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime serverTimeWhenWentOffline
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static bool isOffline
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasPurchasedOrRestored => false;

		public static int inAppLegacyPurchaseCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int inAppConsumablePurchaseCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int inAppNonConsumablePurchaseCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int inAppRestoredPurchaseCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static Dictionary<string, string> inAppPurchaseHistory
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool isFreshInstall
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static DateTime lastDailyOnlineLog
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime lastPlayDate
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime lastQuitDate
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static InAppData.BundleTier lastPurchasedBundle
		{
			get
			{
				return InAppData.BundleTier.None;
			}
			set
			{
			}
		}

		public static bool hasPaidOutFacebookReward
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool allAssetBundlesDownloaded
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int latestAvailableAssetBundlesVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static Dictionary<Characters.CharacterId, HashSet<int>> characterOutfitsSeen
		{
			private get
			{
				return null;
			}
			set
			{
			}
		}

		public static CollectCoinsDummy[] collectCoinsDummyData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool hasSeenFrontScreenFirstTime
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasMadeOneValidPurchase
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static DateTime firstInstallDate
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static string firstInstalledVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool hasAdRemovalUpgrade
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasDoubleCoinsUpgrade
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static Dictionary<Characters.CharacterId, bool> hasCharacterBeenSeen
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<Boards.BoardId, bool> hasBoardBeenSeen
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static bool hasResetTokensForUnlockedCharacters
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasUserRecievedFreeTokenMysteryBox
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static Dictionary<EarnCoinsData.Id, string> earnCurrencyData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static Dictionary<string, string> earnCurrencyCustomSocialLinkData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string lastVersionRated
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static DateTime lastTimeAVideoForKeysWasSeen
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime lastTimeAppWasUpdatedOrInstalled
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static bool wereNotificationsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int numberOfBreadCrumbsShownOnFrontPage
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int ageRestrictionInputVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int ageRestrictionInputMonth
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int ageRestrictionInputYear
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static DateTime welcomePackStartTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static bool cloudSaveEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static DateTime latestSuccessfulCloudSaveSyncTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static DateTime lastCloudSaveReminderShownTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static bool hasCloudSaveCelebrationBeenShown
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int introductionPopupShownCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool hasCloudSaveSuccessfullyPeeked
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool cloudSaveEverEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool cloudSaveEnabledByPeekRoutine
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int nativeLoginCanceledVersion
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool hasUserRunAppBefore
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static Breadcrumb.BreadcrumbSave breadcrumbs
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static SSEventType lastEventTypeShown
		{
			get
			{
				return SSEventType.None;
			}
			set
			{
			}
		}

		public static DateTime lastEventShownTimestamp
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static string lastSeenBundleVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static string previouslySeenBundleVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static List<string> promoCodes
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static List<string> promoCodeIds
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static DateTime dailyGiftLastGiven
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static StoreEventFillerDealSaveData currentStoreFillerDeal
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static event Action onKnownServerTimeChange
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static void OutfitSeen(Characters.CharacterId character, int index)
		{
		}

		public static bool IsCharacterOutfitSeen(Characters.CharacterId character, int index)
		{
			return false;
		}

		public static void IncrementNumberOfBreadCrumbsShownOnFrontPage()
		{
		}

		public static int GetOfferWallCoinsPaidOut(string providerId)
		{
			return 0;
		}

		public static void IncrementOfferWallCoinsPaidOut(string providerId, int coins)
		{
		}
	}
}
