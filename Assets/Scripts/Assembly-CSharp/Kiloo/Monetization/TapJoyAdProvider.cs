using System.Collections.Generic;
using Kiloo.Common.Ads;
using UnityEngine;

namespace Kiloo.Monetization
{
	public class TapJoyAdProvider : AbstractAdProvider
	{
		public const string ID = "tapjoy";

		private List<string> _cachedIDs;

		private bool _completedVideo;

		private bool _addedListeners;

		private List<string> _allVideoCacheIDs;

		public override string id => null;

		public override bool supportsMulticaching => false;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		protected override void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		private void OnVideoStart(string cacheID)
		{
		}

		private void OnViewDidDisappear(string cacheID)
		{
		}

		private void OnVideoComplete()
		{
		}

		private bool IsVideoCacheIDValid(string cacheID)
		{
			return false;
		}

		private void OnVideoError(string error)
		{
		}

		private void OnFullScreenAdSuccess(string cacheID)
		{
		}

		private void OnFullScreenAdFail(string cacheID)
		{
		}

		private void OnInitializeFinished(string result)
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
