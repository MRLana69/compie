using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.FacebookAds.Internal
{
	public class FacebookNativeAdsSimulated : MonoBehaviour, IFacebookNativeAdsBridge
	{
		private bool _adReady;

		private bool _adLoading;

		private bool _initialized;

		private const string CALLBACK_RECEIVER_NAME = "FacebookAdSimulatedReceiver";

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

		public void LogExternalClick(string cacheID)
		{
		}

		public void LogExternalImpression(string cacheID)
		{
		}

		public void AddTestDevice(string deviceID)
		{
		}

		public void SetDebugLogs(bool enableLogs)
		{
		}

		public static FacebookNativeAdsSimulated CreatePlugin()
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
