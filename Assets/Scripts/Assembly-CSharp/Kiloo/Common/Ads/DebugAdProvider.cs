using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kiloo.Common.Ads
{
	public class DebugAdProvider : AbstractAdProvider
	{
		private const int DEVICE_CLOSE_BUTTON_SIZE = 150;

		private const int DEVICE_TEXT_FONT_SIZE = 60;

		private const float SIMULATED_FAIL_CHANCE = 0.15f;

		private const float SIMULATED_CACHE_TIME = 1f;

		private readonly string _id;

		private readonly bool _supportsMulticaching;

		private DebugAdGUI _adGUI;

		private List<string> _cachedVideos;

		private List<string> _cachedInterstitials;

		private MonoBehaviour _interstitialRunner;

		private bool _isCachingInterstitial;

		private bool _isCachingVideo;

		private MonoBehaviour _videoRunner;

		public static bool forceNextCacheToFail;

		public static bool forceCacheToFail;

		private bool errorHappened => false;

		public override string id => null;

		private static bool simulateErrors => false;

		public override bool supportsMulticaching => false;

		public DebugAdProvider(string id, bool supportsMulticahing)
		{
		}

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		protected override void CacheInterstitial(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override bool HasCachedInterstitial(string cacheID)
		{
			return false;
		}

		protected override bool HasCachedVideo(string cacheID)
		{
			return false;
		}

		protected override void OnCacheTimeout(AdType adType, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		protected override void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		private void UpdateAdGuiProperties()
		{
		}

		protected override void ShowInterstitial(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		protected override void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		private IEnumerator CacheInterstitialCoroutine(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
			return null;
		}

		private IEnumerator CacheVideoCoroutine(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
			return null;
		}
	}
}
