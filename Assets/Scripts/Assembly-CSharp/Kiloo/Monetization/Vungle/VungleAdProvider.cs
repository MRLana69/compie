using System.Collections.Generic;
using Kiloo.Common.Ads;
using Kiloo.Monetization.AdBridgeCommon;
using Kiloo.Monetization.Vungle.Internal;

namespace Kiloo.Monetization.Vungle
{
	public class VungleAdProvider : AbstractAdProvider
	{
		public const string ID = "vungle";

		private const int MIN_SUPPORTED_IOS_VERSION = 8;

		private const int MIN_SUPPORTED_KINDLE_API = 22;

		private bool _addedListeners;

		private VungleAdBridge _vungleAdBridge;

		private AdBridgeMethodInvoker _vungleMethodInvoker;

		public override string id => null;

		public override bool supportsMulticaching => false;

		public override List<AdType> adTypesWithClickCallbackSupport => null;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		private bool IsSupportedOnPlatform()
		{
			return false;
		}

		protected override void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		private void AddListeners()
		{
		}

		private void OnAdLoadFailed(string cacheID, AdType adType)
		{
		}

		private void OnAdLoaded(string cacheID, AdType adType)
		{
		}

		protected override void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override bool HasCachedVideo(string cacheID)
		{
			return false;
		}

		protected override void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}
	}
}
