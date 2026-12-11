using System.Collections.Generic;
using Kiloo.Common.Ads;
using UnityEngine;

namespace Kiloo.Monetization.MobVista
{
	public class MobVistaAdProvider : AbstractAdProvider
	{
		public const string ID = "mobvista";

		public override string id => null;

		public override bool supportsMulticaching => false;

		public override List<AdType> adTypesWithClickCallbackSupport => null;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		protected override void OnInitialize(AdProviderConfiguration adProviderConfiguration)
		{
		}

		private void SetupHooks()
		{
		}

		private bool IsFullScreenAdLoaded(string cacheId)
		{
			return false;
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

		protected override void CacheInterstitial(AdCacheSlotInfo adCacheSlot, string cacheID)
		{
		}

		protected override bool HasCachedInterstitial(string cacheID)
		{
			return false;
		}

		protected override void ShowInterstitial(AdCacheSlotInfo adCacheSlot, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		private void OnVideoLoaded(string cacheID)
		{
		}

		private void OnVideoShow(string cacheID)
		{
		}

		private void OnVideoAdClose(string cacheID)
		{
		}

		private void OnVideoAdWatched(string cacheID)
		{
		}

		private void OnVideoLoadFailed(string cacheID)
		{
		}

		private void OnVideoAdClicked(string cacheID)
		{
		}

		private void OnVideoAdShowFailed(string error)
		{
		}

		private void OnInterstitialLoaded(string cacheID)
		{
		}

		private void OnInterstitialShow(string cacheID)
		{
		}

		private void OnInterstitialAdClose(string cacheID)
		{
		}

		private void OnInterstitialAdWatched(string cacheID)
		{
		}

		private void OnInterstitialLoadFailed(string cacheID)
		{
		}

		private void OnInterstitialAdClicked(string unitId)
		{
		}

		private void OnInterstitialAdShowFailed(string error)
		{
		}

		private static void LogError(string msg, Object context = null)
		{
		}

		private static void LogWarning(string msg, Object context = null)
		{
		}

		private static void Log(string msg, Object context = null)
		{
		}
	}
}
