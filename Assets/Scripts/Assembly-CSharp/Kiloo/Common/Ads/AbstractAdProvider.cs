using System;
using System.Collections.Generic;

namespace Kiloo.Common.Ads
{
	public abstract class AbstractAdProvider : AdEventListenerAdapter
	{
		private enum InitState
		{
			Uninitialized = 0,
			Initializing = 1,
			Initialized = 2,
			Unsupported = 3
		}

		protected class EventListenerInvoker : IAdEventListener
		{
			private readonly List<IAdEventListener> _listeners;

			public void AddToStartOfList(IAdEventListener listener)
			{
			}

			public void AddListener(IAdEventListener listener)
			{
			}

			public void RemoveListener(IAdEventListener listener)
			{
			}

			public void Clear()
			{
			}

			public void WillShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public void ShowedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public void CachedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
			{
			}

			public void DismissedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public void StartedCachingAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
			{
			}

			public void FinishedWatchingVideo(string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
			{
			}

			public void FailedToShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public void FailedToInitAdProvider(string providerID)
			{
			}

			public void CachingTimedOut(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
			{
			}

			public void ClickedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			private List<IAdEventListener> CloneListeners()
			{
				return null;
			}

			public void ReachedDailyInterstitialLimit(int limit)
			{
			}

			public void ReachedHourlyInterstitialLimit(int limit)
			{
			}

			public void ReachedNewUserInterstitialLimit(int limit)
			{
			}

			public void ReachedTimeBetweenAdsInterstitialLimit(int limit)
			{
			}

			public void ChangedProvider(AdType adType, AdProviderInfo newProviderInfo, string changedWaterfallID)
			{
			}

			public void PriorityListWrapped(string waterfallID)
			{
			}
		}

		protected static readonly EventListenerInvoker eventInvoker;

		protected static readonly AdCacheSlotInfo DEFAULT_SHOW_SLOT;

		protected static readonly AdLocationInfo DEFAULT_SHOW_LOCATION;

		protected AdCacheSlotInfo _showInterstitialCacheSlot;

		protected AdCacheSlotInfo _showVideoCacheSlot;

		protected AdLocationInfo _showInterstitialAdLocation;

		protected AdLocationInfo _showVideoAdLocation;

		protected AdCacheSlotInfo _showCacheSlot;

		protected AdLocationInfo _showAdLocation;

		protected readonly Dictionary<string, AdCacheSlotInfo> _cacheIDToSlot;

		protected readonly Dictionary<string, string> _cacheIDToTier;

		protected readonly Dictionary<AdCacheSlotInfo, string> _cacheSlotToTier;

		private static readonly Dictionary<string, AbstractAdProvider> _idToAbstractAdProvider;

		private static readonly Dictionary<string, AbstractAdProvider> _idToDebugAdProvider;

		private InitState _initState;

		private bool? _isLoadedAdConstantsRestricted;

		private static IAdSettingsProvider _settingsProvider;

		private Dictionary<AdType, bool> _hasCheckedPlatformSupport;

		protected readonly Dictionary<AdType, bool> _supportedAdTypes;

		private AdType[] _allAdTypes;

		private static Dictionary<string, AbstractAdProvider> idToAdProvider => null;

		public abstract string id { get; }

		public abstract bool supportsMulticaching { get; }

		public virtual List<AdType> adTypesWithClickCallbackSupport => null;

		public bool isCaching { get; private set; }

		public bool isInitializing => false;

		public bool isInitialized => false;

		protected abstract void CheckPlatformSupport(AdProviderConfiguration configuration);

		private void Initialize(AdProviderConfiguration configuration)
		{
		}

		public void SetCurrentTier(AdCacheSlotInfo adCacheSlotInfo, string providerTier)
		{
		}

		public string GetCurrentTier(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		public bool IsSupportedOnPlatform(AdType adType)
		{
			return false;
		}

		private void CheckHasCacheIDs(Dictionary<AdCacheSlotInfo, List<string>> cacheIDs, AdType adType)
		{
		}

		private void CheckOnlineSettingRestriction()
		{
		}

		private bool IsAnyTypeSupportedOnPlatform()
		{
			return false;
		}

		protected virtual void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		protected void FinishInitialization(bool success)
		{
		}

		public static void ClearStaticCollections()
		{
		}

		public static void MapAdProviders(IAdSettingsProvider settingsProvider)
		{
		}

		private static void MapDebugAdProvider()
		{
		}

		private static void MapAbstractAdProviders(IAdSettingsProvider settingsProvider)
		{
		}

		private static IEnumerable<Type> GetAbstractAdProviderSubTypes()
		{
			return null;
		}

		public static void HandleAdConstantsChanged()
		{
		}

		public static bool IsProviderSupportedOnPlatform(string id, AdType adType)
		{
			return false;
		}

		protected List<string> GetAllCacheIDsAsList(AdType adType)
		{
			return null;
		}

		public static AbstractAdProvider GetAdProvider(string id)
		{
			return null;
		}

		public static void AddEventListener(IAdEventListener listener)
		{
		}

		public static void RemoveEventListener(IAdEventListener listener)
		{
		}

		public bool HasCachedAd(AdType adType, string cacheID)
		{
			return false;
		}

		public string GetTierForCacheId(string cacheID)
		{
			return null;
		}

		public bool isCachingSlot(AdCacheSlotInfo info)
		{
			return false;
		}

		public void CacheAd(AdType adType, AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		public bool ShowAd(AdType adType, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
			return false;
		}

		public void TimeoutCaching(AdType adType, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public void FailCaching(AdType adType, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		protected virtual void OnCacheTimeout(AdType adType, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		protected virtual void ShowInterstitial(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocactionInfo, string cacheID)
		{
		}

		protected virtual void CacheInterstitial(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected virtual void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		protected virtual void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected virtual bool HasCachedVideo(string cacheID)
		{
			return false;
		}

		protected virtual bool HasCachedInterstitial(string cacheID)
		{
			return false;
		}

		public override void CachedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		public override void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public override void CachingTimedOut(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private void OnFinishedCaching(string providerID)
		{
		}
	}
}
