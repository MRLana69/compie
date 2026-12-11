using Kiloo.Common.Ads;

namespace Kiloo.Monetization
{
	public class InMobiAdProvider : AbstractAdProvider
	{
		public const string ID = "inmobi";

		private bool _completedVideo;

		private bool _addedListeners;

		public override string id => null;

		public override bool supportsMulticaching => false;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		protected override void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		protected override bool HasCachedInterstitial(string cacheID)
		{
			return false;
		}

		protected override void CacheInterstitial(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void ShowInterstitial(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		protected override void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		protected override bool HasCachedVideo(string cacheID)
		{
			return false;
		}

		private void LogError(string message)
		{
		}
	}
}
