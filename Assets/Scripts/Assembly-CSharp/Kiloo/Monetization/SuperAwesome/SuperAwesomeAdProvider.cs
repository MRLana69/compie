using Kiloo.Common.Ads;
using Kiloo.Monetization.SuperAwesome.Internal;

namespace Kiloo.Monetization.SuperAwesome
{
	public class SuperAwesomeAdProvider : AbstractAdProvider
	{
		public const string ID = "superawesome";

		private const bool ENABLE_TEST_ADS = false;

		private const int MIN_SUPPORTED_IOS_VERSION = 8;

		private const int MIN_SUPPORTED_ANDROID_API_VERSION = 16;

		private SuperAwesomeAdBridge _superAwesomeAdBridge;

		private SuperAwesomeMethodInvoker _superAwesomeMethodInvoker;

		private bool _addedListeners;

		public override string id => null;

		public override bool supportsMulticaching => false;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		private bool IsSupportedOnPlatform()
		{
			return false;
		}

		protected override void OnInitialize(AdProviderConfiguration adProviderConfiguration)
		{
		}

		private void AddListenersIfNotAdded()
		{
		}

		private void UpdateTestAdsState()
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

		protected override void CacheInterstitial(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void ShowInterstitial(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocactionInfo, string cacheID)
		{
		}

		protected override bool HasCachedInterstitial(string cacheID)
		{
			return false;
		}
	}
}
