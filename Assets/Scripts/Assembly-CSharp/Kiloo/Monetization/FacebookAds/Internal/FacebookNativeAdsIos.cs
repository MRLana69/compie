using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.FacebookAds.Internal
{
	public class FacebookNativeAdsIos : MonoBehaviour, IFacebookNativeAdsBridge
	{
		private const string CALL_SOURCE = "FacebookNativeAdBridgeIOS";

		private static FacebookNativeAdsIos _instance;

		private const string CALLBACK_RECEIVER_NAME = "FacebookAdsBridgeReceiver";

		[CompilerGenerated]
		private Action<bool> m_onInitialize;

		[CompilerGenerated]
		private Action<string> m_onNativeAdLoaded;

		[CompilerGenerated]
		private Action<string> m_onNativeAdShown;

		[CompilerGenerated]
		private Action<string> m_onNativeAdClosed;

		[CompilerGenerated]
		private Action<string> m_onNativeAdError;

		[CompilerGenerated]
		private Action<string> m_onNativeClicked;

		[CompilerGenerated]
		private Action<string> m_onNativeLoggedImpression;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoDidLoad;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoError;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoCompleted;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoClosed;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoStarted;

		public event Action<bool> onInitialize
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

		public event Action<string> onNativeAdLoaded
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

		public event Action<string> onNativeAdShown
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

		public event Action<string> onNativeAdClosed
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

		public event Action<string> onNativeAdError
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

		public event Action<string> onNativeClicked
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

		public event Action<string> onNativeLoggedImpression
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

		public event Action<string> onRewardedVideoDidLoad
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

		public event Action<string> onRewardedVideoError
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

		public event Action<string> onRewardedVideoCompleted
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

		public event Action<string> onRewardedVideoClosed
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

		public event Action<string> onRewardedVideoStarted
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

		public void Initialize()
		{
		}

		public bool IsNativeAdLoaded(string cacheID)
		{
			return false;
		}

		public bool IsVideoAdLoaded(string cacheID)
		{
			return false;
		}

		public void CacheNativeAd(string cacheID)
		{
		}

		public void LoadVideoAd(string cacheID)
		{
		}

		public void ShowVideo(string cacheID)
		{
		}

		public void ShowInterstitial(string cacheID)
		{
		}

		public void AddTestDevice(string deviceID)
		{
		}

		public void SetDebugLogs(bool enableLogs)
		{
		}

		private void _callback_onInitialize()
		{
		}

		private void _callback_onNativeAdDidLoad(string cacheID)
		{
		}

		private void _callback_onNativeAdShown(string cacheID)
		{
		}

		private void _callback_onNativeAdClosed(string cacheID)
		{
		}

		private void _callback_onNativeAdError(string error)
		{
		}

		private void _callback_onNativeAdClick(string cacheID)
		{
		}

		private void _callback_onNativeAdFinishHandlingClick(string cacheID)
		{
		}

		private void _callback_onNativeAdWillLogImpression(string cacheID)
		{
		}

		private void _callback_onVideoAdDidLoad(string cacheID)
		{
		}

		private void _callback_onVideoAdDidClick(string cacheID)
		{
		}

		private void _callback_onVideoAdComplete(string cacheID)
		{
		}

		private void _callback_onVideoAdDidClose(string cacheID)
		{
		}

		private void _callback_onVideoAdWillClose(string cacheID)
		{
		}

		private void _callback_onVideoAdWillLogImpression(string cacheID)
		{
		}

		private void _callback_onVideoAdError(string error)
		{
		}

		private void _facebookAdsBridge_InitializePlugin()
		{
		}

		private void _facebookAdsBridge_AddTestDevice(string deviceID)
		{
		}

		private void _facebookAdsBridge_LoadNativeAd(string placementId)
		{
		}

		private void _facebookAdsBridge_ShowNativeAd(string placementId, double width, double height)
		{
		}

		private bool _facebookAdsBridge_IsNativeAdValid(string placementId)
		{
			return false;
		}

		private void _facebookAdsBridge_ShowVideoAd(string placementId)
		{
		}

		private void _facebookAdsBridge_LoadVideoAd(string placementId)
		{
		}

		private bool _facebookAdsBridge_IsVideoAdValid(string placementId)
		{
			return false;
		}

		public static FacebookNativeAdsIos CreatePlugin()
		{
			return null;
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
