using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using UnityEngine;

namespace Kiloo.Monetization.AdBridgeCommon
{
	public class AdBridgeCallbackReceiver : MonoBehaviour
	{
		private bool _hasWatchedVideo;

		private AdBridgeLogger _adBridgeLogger;

		private AbstractAdProvider _adProvider;

		[CompilerGenerated]
		private AdCallback m_onAdLoaded;

		[CompilerGenerated]
		private AdCallback m_onAdLoadFailed;

		[CompilerGenerated]
		private AdCallback m_onAdShowed;

		[CompilerGenerated]
		private AdCallback m_onAdShowFailed;

		[CompilerGenerated]
		private AdCallback m_onAdClosed;

		[CompilerGenerated]
		private AdCallback m_onAdWatched;

		[CompilerGenerated]
		private AdCallback m_onAdClicked;

		public event AdCallback onAdLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event AdCallback onAdLoadFailed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event AdCallback onAdShowed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event AdCallback onAdShowFailed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event AdCallback onAdClosed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event AdCallback onAdWatched
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event AdCallback onAdClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected AdBridgeCallbackReceiver()
		{
		}

		protected void Initialize(AdBridgeLogger adBridgeLogger, AbstractAdProvider adProvider)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdLoaded(string serializedMessage)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdLoadFailed(string serializedMessage)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdClicked(string serializedMessage)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdShowed(string serializedMessage)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdShowFailed(string serializedMessage)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdClosed(string serializedMessage)
		{
		}

		[UsedImplicitly]
		private void CallbackOnAdWatched(string serializedMessage)
		{
		}

		public void SubscribeAdListenerToAdBridgeEvents(IAdEventListener eventListener, string providerTier, Func<AdCacheSlotInfo> getAdCacheSlot, Func<AdLocationInfo> getAdLocation)
		{
		}

		private void OnAdClosed(AdType adType, IAdEventListener eventListener, string providerTier, Func<AdCacheSlotInfo> getAdCacheSlot, Func<AdLocationInfo> getAdLocation)
		{
		}

		protected void Log(string message)
		{
		}

		public static T CreateAdBridgeCallbackReceiver<T>(string callbackReceiverName, AdBridgeLogger adBridgeLogger, AbstractAdProvider adProvider) where T : AdBridgeCallbackReceiver
		{
			return null;
		}
	}
}
