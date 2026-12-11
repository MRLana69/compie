using Kiloo.Common.Ads;

namespace Kiloo.Common.JsonUtil
{
	public class AdSystemEventLogger : AdEventListenerAdapter
	{
		public bool clicked { get; private set; }

		public CacheFailSource cacheFailSource { get; private set; }

		public AdState adState { get; private set; }

		public override void ShowedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void FailedToShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void CachedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		public override void DismissedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void FinishedWatchingVideo(string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		public override void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public override void CachingTimedOut(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public override void PriorityListWrapped(string waterfallID)
		{
		}

		public override void ClickedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		private string GetResultOfVideoShown(AdType adType, string providerId)
		{
			return null;
		}

		private string GetAdShownPrefix(AdType adType)
		{
			return null;
		}

		private string GetVideoShownPrefix()
		{
			return null;
		}

		private string GetIdOfAdlocationBeingShown()
		{
			return null;
		}

		private string GetCurrentProviderIDForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}

		private string GetCurrentProviderTierForCacheSlot(AdCacheSlotInfo adCacheSlotInfo)
		{
			return null;
		}
	}
}
