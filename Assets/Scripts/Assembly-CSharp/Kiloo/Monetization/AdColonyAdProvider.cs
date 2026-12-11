using System.Collections.Generic;
using Kiloo.Common.Ads;
using UnityEngine;

namespace Kiloo.Monetization
{
	public class AdColonyAdProvider : AbstractAdProvider
	{
		public const string ID = "adcolony";

		private bool _addedListeners;

		private bool _receivedReward;

		private readonly HashSet<string> _availableVideos;

		public override string id => null;

		public override bool supportsMulticaching => false;

		protected override void CheckPlatformSupport(AdProviderConfiguration configuration)
		{
		}

		protected override bool HasCachedVideo(string cacheID)
		{
			return false;
		}

		private bool IsVideoExpired(string cacheID)
		{
			return false;
		}

		protected override void OnInitialize(AdProviderConfiguration configuration)
		{
		}

		protected override void CacheVideo(AdCacheSlotInfo adCacheSlotInfo, string cacheID)
		{
		}

		protected override void ShowVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, string cacheID)
		{
		}

		private void AdStarted()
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
