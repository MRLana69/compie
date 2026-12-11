using System.Collections.Generic;
using Kiloo.Common.Ads;

namespace Kiloo.Monetization.FacebookAds
{
	public class FacebookAdProvider : AbstractAdProvider
	{
		public const string ID = "facebook";

		private bool _addedListeners;

		private bool _videoWatched;

		private readonly Dictionary<AdCacheSlotInfo, string> _adCacheSlotToCacheId;

		public override string id => null;

		public override bool supportsMulticaching => false;

		public override List<AdType> adTypesWithClickCallbackSupport => null;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		protected override void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		protected override void CacheInterstitial(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void ShowInterstitial(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		protected override bool HasCachedInterstitial(string cacheID)
		{
			return false;
		}

		protected override void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheId)
		{
		}

		protected override bool HasCachedVideo(string cacheID)
		{
			return false;
		}

		private void Log(string message)
		{
		}

		private void LogWarning(string message)
		{
		}

		private void LogError(string message)
		{
		}
	}
}
