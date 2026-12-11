using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.SupersonicPlugin.Internal
{
	public class SupersonicIOS : MonoBehaviour, ISupersonicPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "SupersonicBridgeReceiver";

		private const string MEDIATION_SEGMENT_COPPA = "COPPA";

		[CompilerGenerated]
		private Action<bool> m_onInitFinished;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoAdShowFailed;

		[CompilerGenerated]
		private Action m_onRewardedVideoAdOpened;

		[CompilerGenerated]
		private Action m_onRewardedVideoAdClosed;

		[CompilerGenerated]
		private Action<bool> m_onRewardedVideoAvailabilityChanged;

		[CompilerGenerated]
		private Action m_onRewardedVideoAdStarted;

		[CompilerGenerated]
		private Action m_onRewardedVideoAdEnded;

		[CompilerGenerated]
		private Action<string> m_onRewardedVideoAdRewarded;

		[CompilerGenerated]
		private Action m_onInterstitialAdReady;

		[CompilerGenerated]
		private Action<string> m_onInterstitialAdLoadFailed;

		[CompilerGenerated]
		private Action m_onInterstitialAdOpened;

		[CompilerGenerated]
		private Action m_onInterstitialAdClosed;

		[CompilerGenerated]
		private Action m_onInterstitialAdShowSucceeded;

		[CompilerGenerated]
		private Action<string> m_onInterstitialAdShowFailed;

		[CompilerGenerated]
		private Action m_onInterstitialAdClicked;

		[CompilerGenerated]
		private Action<string> m_onOfferWallAvailable;

		[CompilerGenerated]
		private Action m_onOfferWallOpened;

		[CompilerGenerated]
		private Action<string> m_onOfferWallShowFailed;

		[CompilerGenerated]
		private Action<string> m_onOfferWallAdCredited;

		[CompilerGenerated]
		private Action<string> m_onGetOfferWallCreditsFailed;

		[CompilerGenerated]
		private Action m_onOfferWallClosed;

		public event Action<bool> onInitFinished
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

		public event Action<string> onRewardedVideoAdShowFailed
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

		public event Action onRewardedVideoAdOpened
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

		public event Action onRewardedVideoAdClosed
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

		public event Action<bool> onRewardedVideoAvailabilityChanged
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

		public event Action onRewardedVideoAdStarted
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

		public event Action onRewardedVideoAdEnded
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

		public event Action<string> onRewardedVideoAdRewarded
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

		public event Action onInterstitialAdReady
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

		public event Action<string> onInterstitialAdLoadFailed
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

		public event Action onInterstitialAdOpened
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

		public event Action onInterstitialAdClosed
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

		public event Action onInterstitialAdShowSucceeded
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

		public event Action<string> onInterstitialAdShowFailed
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

		public event Action onInterstitialAdClicked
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

		public event Action<string> onOfferWallAvailable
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

		public event Action onOfferWallOpened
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

		public event Action<string> onOfferWallShowFailed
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

		public event Action<string> onOfferWallAdCredited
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

		public event Action<string> onGetOfferWallCreditsFailed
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

		public event Action onOfferWallClosed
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

		public void callback_onInitFinished(string msg)
		{
		}

		public void callback_onRewardedVideoShowFail(string error)
		{
		}

		public void callback_onRewardedVideoAdOpened()
		{
		}

		public void callback_onRewardedVideoAdClosed()
		{
		}

		public void callback_onVideoAvailabilityChanged(string state)
		{
		}

		public void callback_onVideoStart()
		{
		}

		public void callback_onVideoEnd()
		{
		}

		public void callback_onRewardedVideoAdRewarded(string rewardInfo)
		{
		}

		public void callback_onInterstitialReady()
		{
		}

		public void callback_onInterstitialLoadFailed(string error)
		{
		}

		public void callback_onInterstitialOpen()
		{
		}

		public void callback_onInterstitialClose()
		{
		}

		public void callback_onInterstitialShowSuccess()
		{
		}

		public void callback_onInterstitialShowFailed(string error)
		{
		}

		public void callback_onInterstitialClick()
		{
		}

		public void callback_onOfferwallAvailable(string isAvailable)
		{
		}

		public void callback_onOfferwallOpened()
		{
		}

		public void callback_onOfferwallShowFailed(string error)
		{
		}

		public void callback_onOfferwallAdCredited(string credits)
		{
		}

		public void callback_onGetOfferwallCreditsFailed(string error)
		{
		}

		public void callback_onOfferwallClosed()
		{
		}

		public static SupersonicIOS CreatePlugin()
		{
			return null;
		}

		public void Init(string appKey, string userId)
		{
		}

		private static void _supersonicplugin_init(string appKey, string userId)
		{
		}

		private static void _supersonicplugin_validateIntegration()
		{
		}

		private static bool _supersonicplugin_isRewardedVideoAvailable()
		{
			return false;
		}

		private static void _supersonicplugin_loadInterstitial()
		{
		}

		private static bool _supersonicplugin_isInterstitialReady()
		{
			return false;
		}

		private static bool _supersonicplugin_isInterstitialPlacementCapped(string placementName)
		{
			return false;
		}

		private static void _supersonicplugin_showInterstitial()
		{
		}

		private static void _supersonicplugin_showInterstitialWithPlacement(string placementName)
		{
		}

		private static void _supersonicplugin_showRewardedVideo()
		{
		}

		private static void _supersonicplugin_showRewardedVideoWithPlacement(string placementName)
		{
		}

		private static void _supersonicplugin_shouldTrackNetworkState(bool shouldTrack)
		{
		}

		private static void _supersonicplugin_setDebugLogsEnabled(bool enabled)
		{
		}

		private static void _supersonicplugin_setMediationSegment(string segment)
		{
		}

		public void ValidateIntegration()
		{
		}

		public bool IsRewardedVideoAvailable()
		{
			return false;
		}

		public void LoadInterstitial()
		{
		}

		public bool IsInterstitialReady()
		{
			return false;
		}

		public bool IsInterstitialPlacementCapped(string placementName)
		{
			return false;
		}

		public void ShowInterstitial()
		{
		}

		public void ShowInterstitial(string placementName)
		{
		}

		public void ShowRewardedVideo()
		{
		}

		public void ShowRewardedVideo(string placementName)
		{
		}

		public void ShouldTrackNetworkState(bool shouldTrack)
		{
		}

		public void SetDebugLogsEnabled(bool enabled)
		{
		}

		public void ShowOfferWall()
		{
		}

		public bool IsOfferWallAvailable()
		{
			return false;
		}

		public void GetOfferWallCredits()
		{
		}
	}
}
