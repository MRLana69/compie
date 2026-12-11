using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Ads
{
	public class AdController
	{
		private class CacheList
		{
			public readonly List<AdCacheSlot> list;

			public readonly int capacity;

			private int _slotToShowNext;

			public int count => 0;

			public CacheList(int capacity)
			{
			}

			public void Add(AdCacheSlot cacheSlot)
			{
			}

			public AdCacheSlot GetSlotToShow()
			{
				return null;
			}

			public void AdvanceShowPointer()
			{
			}
		}

		public class EventHandler : AdEventListenerAdapter
		{
			private AdController _controller;

			public EventHandler(AdController controller)
			{
			}

			public override void ShowedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public override void DismissedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			public override void FailedToInitAdProvider(string providerID)
			{
			}

			public override void CachingTimedOut(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
			{
			}

			public override void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
			{
			}

			public override void CachedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
			{
			}

			private bool IncrementFailCount(string waterfallID)
			{
				return false;
			}

			public override void FailedToShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
			{
			}

			private void HandleFail(string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
			{
			}
		}

		private readonly IAdSettingsProvider _settings;

		private readonly List<AdCacheSlot> _adCacheSlots;

		private readonly Dictionary<string, PriorityList> _idToPriorityList;

		private DateTime _timeOfLastInterstitial;

		private Dictionary<AdLocationInfo, DateTime> _timeOfLastAdAtLocation;

		private InterstitialStats _interstitialStats;

		private List<IAdEventListener> _eventListeners;

		private const int DEFAULT_NUMBER_OF_VIDEO_ADS_TO_CACHE = 2;

		private const int DEFAULT_NUMBER_OF_INTERSTITIALS_TO_CACHE = 1;

		private const float DEFAULT_AD_EXPIRY_MIN_CHECK_INTERVAL = 10f;

		private const float DEFAULT_AD_EXPIRY_MAX_CHECK_INTERVAL = 30f;

		private const string ONLINE_SETTINGS_KEY_AD_MIN_EXPIRY_CHECK_INTERVAL = "ad_expiry_min_check_interval";

		private const string ONLINE_SETTINGS_KEY_AD_MAX_EXPIRY_CHECK_INTERVAL = "ad_expiry_max_check_interval";

		private readonly Dictionary<AdType, CacheList> _cacheLists;

		private Coroutine _checkCachesCoroutine;

		private static float adExpiryMaxCheckInterval => 0f;

		private static float adExpiryMinCheckInterval => 0f;

		public bool allowReCacheOnFail { get; set; }

		public AdController(IAdSettingsProvider settings, ICollection<AdCacheSlotInfo> adCacheSlots, InterstitialStats interstitialStats)
		{
		}

		public void UpdateInterstitialStats(InterstitialStats stats)
		{
		}

		public void AddEventListener(IAdEventListener eventListener)
		{
		}

		public void RemoveEventListener(IAdEventListener eventListener)
		{
		}

		public bool IsCached(AdLocationInfo adLocationInfo)
		{
			return false;
		}

		private List<AdCacheSlot> GetCachedSlots(AdType adType)
		{
			return null;
		}

		public bool IsCaching(AdCacheSlotInfo adCacheSlotInfo)
		{
			return false;
		}

		private IEnumerator CheckCacheExpiredCoroutine()
		{
			return null;
		}

		public void Cache(AdCacheSlot specificCacheSlot = null)
		{
		}

		public bool Show(AdLocationInfo adLocationInfo)
		{
			return false;
		}

		public void ChangeToNextProvider()
		{
		}

		public string GetInfo()
		{
			return null;
		}

		public void SetDebugPriorityListVersion(AdType adType, string version)
		{
		}

		public bool IsCachedDebug(AdCacheSlotInfo adCacheSlotInfo)
		{
			return false;
		}

		public bool IsProviderCachedDebug(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
		{
			return false;
		}

		public bool IsProviderCachingDebug(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
		{
			return false;
		}

		public Dictionary<string, bool> GetDebugProviderListState(AdType adType)
		{
			return null;
		}

		public List<AdProviderInfo> DebugGetProviderListForSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		public void DebugShowAdOnSlot(AdCacheSlotInfo adCacheSlot)
		{
		}

		public void DebugCacheAdOnSlot(AdCacheSlotInfo adCacheSlot)
		{
		}

		public void DebugShowAdForProvider(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public void DebugCacheAdForProvider(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public string DebugGetCacheIdForProvider(AdProviderInfo adProviderInfo, AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		public string GetCurrentProviderIDForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		public string GetCurrentProviderTierForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		public string GetHighestPriorityCachedProviderTierForSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		public string GetNextProviderInWaterfall(AdLocationInfo adLocationInfo)
		{
			return null;
		}

		public uint GetGracePeriodValue()
		{
			return 0u;
		}

		public bool GetAvailabilityForLocation(string locationID)
		{
			return false;
		}

		public bool GetAvailabilityForAdCacheSlot(string cacheSlotId)
		{
			return false;
		}

		public bool AreInterstitialsAllowed()
		{
			return false;
		}

		public bool HasPriorityListWrapped(string cacheSlotId)
		{
			return false;
		}

		private bool HasPriorityListChanged(AdCacheSlot adCacheSlot)
		{
			return false;
		}

		private void UpdatePriorityListForID(string waterfallID, AdType adType, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private PriorityList CreatePriorityListForID(string waterfallID, AdType adType, IAdSettingsProvider settings, AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		[CanBeNull]
		public string GetWaterfallID(AdCacheSlotInfo adCacheSlot)
		{
			return null;
		}

		public List<AdProviderInfo> GetProvidersForCacheSlot(AdCacheSlot adCacheSlot)
		{
			return null;
		}

		[CanBeNull]
		private AbstractAdProvider GetCurrentProvider(AdCacheSlot adCacheSlot)
		{
			return null;
		}

		[CanBeNull]
		private AdProviderInfo GetCurrentProviderInfo(AdCacheSlot adCacheSlot)
		{
			return null;
		}

		[CanBeNull]
		public AdCacheSlot GetAdCacheSlotFromID(string adCacheSlotId)
		{
			return null;
		}
	}
}
