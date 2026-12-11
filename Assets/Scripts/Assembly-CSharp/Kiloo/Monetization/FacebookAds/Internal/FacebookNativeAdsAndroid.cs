using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.FacebookAds.Internal
{
	public class FacebookNativeAdsAndroid : MonoBehaviour, IFacebookNativeAdsBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "FacebookAdAndroidReceiver";

		private AndroidJavaObject _androidBridge;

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

		private void Call(string method, params object[] args)
		{
		}

		private T Call<T>(string method, params object[] args)
		{
			return default;
		}

		public void Initialize()
		{
		}

		public bool IsNativeAdLoaded(string cacheID)
		{
			return false;
		}

		public void CacheNativeAd(string cacheID)
		{
		}

		public void ShowInterstitial(string cacheID)
		{
		}

		public bool IsVideoAdLoaded(string cacheID)
		{
			return false;
		}

		public void LoadVideoAd(string cacheID)
		{
		}

		public void ShowVideo(string cacheID)
		{
		}

		public void AddTestDevice(string deviceID)
		{
		}

		public void SetDebugLogs(bool enableLogs)
		{
		}

		private void _callback_onNativeAdClosed(string cacheID)
		{
		}

		private void _callback_onNativeAdInitialize(string succeeded)
		{
		}

		private void _callback_onNativeAdShown(string cacheId)
		{
		}

		private void _callback_onNativeAdLoaded(string cacheID)
		{
		}

		private void _callback_onNativeAdError(string error)
		{
		}

		private void _callback_onNativeAdCacheError(string cacheID)
		{
		}

		private void _callback_onNativeAdClicked(string cacheID)
		{
		}

		private void _callback_onNativeLoggedImpression(string cacheID)
		{
		}

		private void _callback_onRewardedVideoDidLoad(string placementID)
		{
		}

		private void _callback_onVideoAdError(string message)
		{
		}

		private void _callback_onVideoCacheAdError(string cacheID)
		{
		}

		private void _callback_onRewardedVideoCompleted(string placementID)
		{
		}

		private void _callback_onRewardedVideoClosed(string placementID)
		{
		}

		private void _callback_onRewardedVideoStarted(string placementID)
		{
		}

		public static FacebookNativeAdsAndroid CreatePlugin()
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
