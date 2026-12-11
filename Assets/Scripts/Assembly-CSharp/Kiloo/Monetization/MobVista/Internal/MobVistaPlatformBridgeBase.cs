using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.MobVista.Internal
{
	public abstract class MobVistaPlatformBridgeBase : MonoBehaviour, IMobVistaPlatformBridge
	{
		[CompilerGenerated]
		private MobVistaVideoShowEvent m_onVideoShow;

		[CompilerGenerated]
		private MobVistaVideoAdShowFailedEvent m_onVideoAdShowFailed;

		[CompilerGenerated]
		private MobVistaVideoAdCloseEvent m_onVideoAdClose;

		[CompilerGenerated]
		private MobVistaVideoAdWatchedEvent m_onVideoAdWatched;

		[CompilerGenerated]
		private MobVistaVideoLoadFailedEvent m_onVideoLoadFailed;

		[CompilerGenerated]
		private MobVistaVideoLoaded m_onVideoLoaded;

		[CompilerGenerated]
		private MobVistaVideoAdClicked m_onVideoAdClicked;

		[CompilerGenerated]
		private MobVistaVideoShowEvent m_onInterstitialShow;

		[CompilerGenerated]
		private MobVistaVideoAdShowFailedEvent m_onInterstitialAdShowFailed;

		[CompilerGenerated]
		private MobVistaVideoAdCloseEvent m_onInterstitialAdClose;

		[CompilerGenerated]
		private MobVistaVideoAdWatchedEvent m_onInterstitialAdWatched;

		[CompilerGenerated]
		private MobVistaVideoLoadFailedEvent m_onInterstitialLoadFailed;

		[CompilerGenerated]
		private MobVistaVideoLoaded m_onInterstitialLoaded;

		[CompilerGenerated]
		private MobVistaVideoAdClicked m_onInterstitialAdClicked;

		protected abstract string platform { get; }

		public event MobVistaVideoShowEvent onVideoShow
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

		public event MobVistaVideoAdShowFailedEvent onVideoAdShowFailed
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

		public event MobVistaVideoAdCloseEvent onVideoAdClose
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

		public event MobVistaVideoAdWatchedEvent onVideoAdWatched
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

		public event MobVistaVideoLoadFailedEvent onVideoLoadFailed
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

		public event MobVistaVideoLoaded onVideoLoaded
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

		public event MobVistaVideoAdClicked onVideoAdClicked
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

		public event MobVistaVideoShowEvent onInterstitialShow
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

		public event MobVistaVideoAdShowFailedEvent onInterstitialAdShowFailed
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

		public event MobVistaVideoAdCloseEvent onInterstitialAdClose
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

		public event MobVistaVideoAdWatchedEvent onInterstitialAdWatched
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

		public event MobVistaVideoLoadFailedEvent onInterstitialLoadFailed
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

		public event MobVistaVideoLoaded onInterstitialLoaded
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

		public event MobVistaVideoAdClicked onInterstitialAdClicked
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

		public abstract void Initialize(string appId, string sdkKey, bool consent);

		public abstract bool IsFullScreenAdLoaded(string placementId);

		public abstract void LoadFullScreenAd(string placementId);

		public abstract void ShowFullScreenAd(string placementId);

		public abstract bool IsInterstitialAdLoaded(string placementId);

		public abstract void LoadInterstitialAd(string placementId);

		public abstract void ShowInterstitialAd(string placementId);

		public abstract void EnableDebugLogs();

		public abstract void DisableDebugLogs();

		public void CallBackOnVideoAdShow(string placement)
		{
		}

		public void CallBackOnVideoAdClose(string placement)
		{
		}

		public void CallBackOnVideoAdWatched(string placement)
		{
		}

		public void CallBackOnVideoAdShowFailed(string placement)
		{
		}

		public void CallBackOnVideoLoadFailed(string placement)
		{
		}

		public void CallBackOnVideoLoaded(string cacheID)
		{
		}

		public void CallBackOnVideoAdClicked(string placement)
		{
		}

		public void CallBackOnInterstitialAdShow(string placement)
		{
		}

		public void CallBackOnInterstitialAdClose(string placement)
		{
		}

		public void CallBackOnInterstitialAdWatched(string placement)
		{
		}

		public void CallBackOnInterstitialAdShowFailed(string placement)
		{
		}

		public void CallBackOnInterstitialLoadFailed(string placement)
		{
		}

		public void CallBackOnInterstitialLoaded(string cacheID)
		{
		}

		public void CallBackOnInterstitialAdClicked(string cacheID)
		{
		}

		public void CallBackOnEndcardShow(string id)
		{
		}

		public void CallBackOnVideoComplete(string id)
		{
		}

		protected void LogError(string msg, Object context = null)
		{
		}

		protected void LogWarning(string msg, Object context = null)
		{
		}

		protected void Log(string msg, Object context = null)
		{
		}
	}
}
