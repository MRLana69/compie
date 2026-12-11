using System;
using System.Collections;
using System.Collections.Generic;

namespace Kiloo.Common.Ads
{
	public class AdCacheSlot : AdEventListenerAdapter
	{
		private const float CHECK_TIMEOUT_INTERVAL = 0.5f;

		private const float INITIALIZE_WAIT_TIME_SECONDS = 5f;

		private const bool DEFAULT_SHOULD_TRAVERSE_WATERFALL_ON_SHOW = true;

		private const bool DEFAULT_SHOULD_TRAVERSE_WATERFALL_FOR_IS_CACHED = true;

		private const string ONLINE_SETTINGS_KEY_SHOULD_TRAVERSE_WATERFALL_ON_SHOW = "should_traverse_waterfall_on_show";

		private const string ONLINE_SETTINGS_KEY_SHOULD_TRAVERSE_WATERFALL_FOR_IS_CACHED = "should_traverse_waterfall_for_is_cached";

		private AbstractAdProvider _adProvider;

		private AdProviderInfo _adProviderInfo;

		private IAdSettingsProvider _settingsProvider;

		private IEnumerator _cacheCoroutine;

		private bool _shouldRestartIsCachingCheck;

		private IEnumerator _unavailableCoroutine;

		public readonly AdCacheSlotInfo info;

		public readonly string waterfallID;

		private bool hasProvider => false;

		public bool isCurrentProviderCaching => false;

		public AdCacheSlot(AdCacheSlotInfo info, string waterfallID)
		{
		}

		public void SetSettingsProvider(IAdSettingsProvider settingsProvider)
		{
		}

		public void SetAdProvider(AdProviderInfo newProviderInfo)
		{
		}

		public string GetCurrentAdProviderTier()
		{
			return null;
		}

		private string GetCacheId(string providerTier)
		{
			return null;
		}

		public string GetHighestPriorityCachedProviderTier()
		{
			return null;
		}

		public bool IsCached()
		{
			return false;
		}

		public bool IsCurrentProviderCached()
		{
			return false;
		}

		public bool Show(AdLocationInfo adLocationInfo)
		{
			return false;
		}

		private List<AdProviderInfo> GetSortedProviderList()
		{
			return null;
		}

		public void Cache()
		{
		}

		private IEnumerator WaitWhileConditionOrUntilTimedOut(Func<bool> condition, float timeoutInSeconds)
		{
			return null;
		}

		private IEnumerator WaitWhileUnavailableThenCache()
		{
			return null;
		}

		private IEnumerator CacheCoroutine()
		{
			return null;
		}

		public override void StartedCachingAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public override void ChangedProvider(AdType adType, AdProviderInfo newProviderInfo, string changedWaterfallID)
		{
		}

		public override void DismissedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void FinishedWatchingVideo(string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void FailedToShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private void MakeSureAdIsCached(string providerID, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public bool HasProviderTierCachedAdDebug(AdProviderInfo adProviderInfo)
		{
			return false;
		}

		public bool IsProviderTierCachingAdDebug(AdProviderInfo adProviderInfo)
		{
			return false;
		}

		public void DebugCacheAdOnProviderTier(AdProviderInfo adProviderInfo)
		{
		}

		public void DebugShowAdOnProviderTier(AdProviderInfo adProviderInfo)
		{
		}

		public string DebugGetCacheIdForProvider(AdProviderInfo adProviderInfo)
		{
			return null;
		}

		public List<AdProviderInfo> DebugGetProviderListForSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}
	}
}
