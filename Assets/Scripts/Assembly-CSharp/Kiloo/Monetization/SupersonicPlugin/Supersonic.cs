using System;
using System.Runtime.CompilerServices;
using Kiloo.Common.Ads;
using Kiloo.Monetization.SupersonicPlugin.Internal;
using UnityEngine;

namespace Kiloo.Monetization.SupersonicPlugin
{
	public static class Supersonic
	{
		private static ISupersonicPlatformBridge _platformBridge;

		private static bool _rewardedVideoIsAvailable;

		private const int MINIMUM_SUPPORTED_ANDROID_API = 17;

		private const int DISALLOWED_INTERSTITIAL_ANDROID_API = 26;

		private const int MINIMUM_SUPPORTED_IOS_VERSION = 8;

		[CompilerGenerated]
		private static Action<bool> m_onInitFinished;

		[CompilerGenerated]
		private static Action<string> m_onRewardedVideoAdShowFailed;

		[CompilerGenerated]
		private static Action m_onRewardedVideoAdOpened;

		[CompilerGenerated]
		private static Action m_onRewardedVideoAdClosed;

		[CompilerGenerated]
		private static Action<string> m_onRewardedVideoAdRewarded;

		[CompilerGenerated]
		private static Action<bool> m_onRewardedVideoAvailabilityChanged;

		[CompilerGenerated]
		private static Action m_onRewardedVideoAdStarted;

		[CompilerGenerated]
		private static Action m_onRewardedVideoAdEnded;

		[CompilerGenerated]
		private static Action m_onInterstitialAdReady;

		[CompilerGenerated]
		private static Action<string> m_onInterstitialAdLoadFailed;

		[CompilerGenerated]
		private static Action m_onInterstitialAdOpened;

		[CompilerGenerated]
		private static Action m_onInterstitialAdClosed;

		[CompilerGenerated]
		private static Action m_onInterstitialAdShowSucceeded;

		[CompilerGenerated]
		private static Action<string> m_onInterstitialAdShowFailed;

		[CompilerGenerated]
		private static Action m_onInterstitialAdClicked;

		[CompilerGenerated]
		private static Action<string> m_onOfferwallAvailable;

		[CompilerGenerated]
		private static Action m_onOfferwallOpened;

		[CompilerGenerated]
		private static Action<string> m_onOfferwallShowFailed;

		[CompilerGenerated]
		private static Action<string> m_onOfferwallAdCredited;

		[CompilerGenerated]
		private static Action<string> m_onGetOfferwallCreditsFailed;

		[CompilerGenerated]
		private static Action m_onOfferwallClosed;

		public static event Action<bool> onInitFinished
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

		public static event Action<string> onRewardedVideoAdShowFailed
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

		public static event Action onRewardedVideoAdOpened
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

		public static event Action onRewardedVideoAdClosed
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

		public static event Action<string> onRewardedVideoAdRewarded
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

		public static event Action<bool> onRewardedVideoAvailabilityChanged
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

		public static event Action onRewardedVideoAdStarted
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

		public static event Action onRewardedVideoAdEnded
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

		public static event Action onInterstitialAdReady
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

		public static event Action<string> onInterstitialAdLoadFailed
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

		public static event Action onInterstitialAdOpened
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

		public static event Action onInterstitialAdClosed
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

		public static event Action onInterstitialAdShowSucceeded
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

		public static event Action<string> onInterstitialAdShowFailed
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

		public static event Action onInterstitialAdClicked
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

		public static event Action<string> onOfferwallAvailable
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

		public static event Action onOfferwallOpened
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

		public static event Action<string> onOfferwallShowFailed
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

		public static event Action<string> onOfferwallAdCredited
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

		public static event Action<string> onGetOfferwallCreditsFailed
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

		public static event Action onOfferwallClosed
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

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		public static bool IsInitialized()
		{
			return false;
		}

		public static bool IsSupportedOnPlatform(AdType adType)
		{
			return false;
		}

		private static void SetupEvents()
		{
		}

		public static void Init(string appKey, string userId)
		{
		}

		public static void ShowInterstitial()
		{
		}

		public static void ShowInterstitial(string placementName)
		{
		}

		public static void LoadInterstitial()
		{
		}

		public static bool IsInterstitialReady()
		{
			return false;
		}

		private static bool IsInterstitialPlacementCapped(string placementName)
		{
			return false;
		}

		public static void ShowRewardedVideo()
		{
		}

		public static void ShowRewardedVideo(string placementName)
		{
		}

		public static bool IsRewardedVideoAvailable()
		{
			return false;
		}

		public static void ShowOfferwall()
		{
		}

		public static bool IsOfferwallAvailable()
		{
			return false;
		}

		public static void GetOfferwallCredits()
		{
		}

		public static void ValidateIntegration()
		{
		}

		public static void ShouldTrackNetworkState(bool shouldTrack)
		{
		}
	}
}
