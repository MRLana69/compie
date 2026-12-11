using System;
using System.Collections.Generic;
using Kiloo.Common.Ads;
using UnityEngine;

namespace Kiloo.Monetization.AdBridgeCommon
{
	public abstract class AdBridgeBase<TAdBridgeCallbackReceiver, TAdBridgeMethodInvoker> : IAdBridge where TAdBridgeCallbackReceiver : AdBridgeCallbackReceiver where TAdBridgeMethodInvoker : AdBridgeMethodInvoker
	{
		private bool _hasWatchedVideo;

		private AdBridgeLogger _adBridgeLogger;

		protected AbstractAdProvider _adProvider;

		protected AdBridgePlatformData _adBridgePlatformData;

		protected abstract bool isLoggingEnabled { get; }

		protected abstract Dictionary<RuntimePlatform, AdBridgePlatformData> adBridgePlatformDataEntries { get; }

		public TAdBridgeCallbackReceiver adBridgeCallbackReceiver { get; private set; }

		public TAdBridgeMethodInvoker adBridgeMethodInvoker { get; private set; }

		protected AdBridgeBase(AbstractAdProvider adProvider)
		{
		}

		public void Initialize(params object[] initializeParams)
		{
		}

		private void CreateAdBridgeComponents()
		{
		}

		private TAdBridgeCallbackReceiver CreateAdBridgeCallbackReceiver()
		{
			return null;
		}

		private TAdBridgeMethodInvoker CreateAdBridgeMethodInvoker()
		{
			return null;
		}

		private AdBridgePlatformData GetAdBridgePlatformDataForCurrentPlatform()
		{
			return null;
		}

		public void SubscribeAdListenerToAdBridgeEvents(IAdEventListener eventListener, string providerTier, Func<AdCacheSlotInfo> getAdCacheSlot, Func<AdLocationInfo> getAdLocation)
		{
		}

		protected void Log(string message)
		{
		}
	}
}
