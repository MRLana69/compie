using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kiloo.Monetization.FacebookAds.Internal;
using UnityEngine;

namespace Kiloo.Monetization.FacebookAds
{
	public static class FacebookNativeAds
	{
		private static IFacebookNativeAdsBridge _platformBridge;

		private const int MINIMUM_SUPPORTED_IOS_VERSION = 9;

		[CompilerGenerated]
		private static Action<bool> m_onNativeInitialize;

		[CompilerGenerated]
		private static Action<string> m_onNativeDidLoad;

		[CompilerGenerated]
		private static Action<string> m_onNativeAdShown;

		[CompilerGenerated]
		private static Action<string> m_onNativeAdClosed;

		[CompilerGenerated]
		private static Action<string> m_onNativeAdClicked;

		[CompilerGenerated]
		private static Action<string> m_onNativeAdError;

		[CompilerGenerated]
		private static Action<string> m_onVideoDidLoad;

		[CompilerGenerated]
		private static Action<string> m_onVideoError;

		[CompilerGenerated]
		private static Action<string> m_onVideoViewStarted;

		[CompilerGenerated]
		private static Action<string> m_onVideoViewFinished;

		[CompilerGenerated]
		private static Action<string> m_onVideoViewClosed;

		public static event Action<bool> onNativeInitialize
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

		public static event Action<string> onNativeDidLoad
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

		public static event Action<string> onNativeAdShown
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

		public static event Action<string> onNativeAdClosed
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

		public static event Action<string> onNativeAdClicked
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

		public static event Action<string> onNativeAdError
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

		public static event Action<string> onVideoDidLoad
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

		public static event Action<string> onVideoError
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

		public static event Action<string> onVideoViewStarted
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

		public static event Action<string> onVideoViewFinished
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

		public static event Action<string> onVideoViewClosed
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

		private static bool IsInitialized()
		{
			return false;
		}

		public static bool IsSupportedOnPlatform()
		{
			return false;
		}

		private static void InstantiateNativeBridge()
		{
		}

		public static void AddTestDevices(List<string> deviceIDs)
		{
		}

		public static void AddTestDevice(string deviceID)
		{
		}

		public static void Initialize()
		{
		}

		public static bool IsCachedVideoAvailable(string placementId)
		{
			return false;
		}

		public static bool IsNativeAdLoaded(string cacheID)
		{
			return false;
		}

		public static void CacheNativeAd(string cacheID)
		{
		}

		public static void LoadVideoAd(string cacheID)
		{
		}

		public static void ShowVideo(string cacheID)
		{
		}

		public static void ShowInterstitial(string cacheID)
		{
		}

		private static void OnInitialize(bool succeeded)
		{
		}

		private static void OnNativeDidLoad(string cacheID)
		{
		}

		private static void OnNativeAdShown(string cacheID)
		{
		}

		private static void OnNativeAdClosed(string cacheID)
		{
		}

		private static void OnNativeAdError(string message)
		{
		}

		private static void OnVideoDidLoad(string cacheID)
		{
		}

		private static void OnVideoError(string placement)
		{
		}

		private static void OnVideoViewStarted(string message)
		{
		}

		private static void OnVideoViewFinished(string message)
		{
		}

		private static void OnVideoViewClosed(string message)
		{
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
