using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.SupersonicPlugin.Internal
{
	public class SupersonicAndroid : MonoBehaviour, ISupersonicPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "SupersonicBridgeReceiver";

		private const string MEDIATION_SEGMENT_COPPA = "COPPA";

		private AndroidJavaObject _androidBridge;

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

		public void callback_onRewardedVideoAdShowFailed(string error)
		{
		}

		public void callback_onRewardedVideoAdOpened()
		{
		}

		public void callback_onRewardedVideoAdClosed()
		{
		}

		public void callback_onRewardedVideoAvailabilityChanged(string state)
		{
		}

		public void callback_onRewardedVideoAdStarted()
		{
		}

		public void callback_onRewardedVideoAdEnded()
		{
		}

		public void callback_onRewardedVideoAdRewarded(string rewardInfo)
		{
		}

		public void callback_onInterstitialAdReady()
		{
		}

		public void callback_onInterstitialAdLoadFailed(string error)
		{
		}

		public void callback_onInterstitialAdOpened()
		{
		}

		public void callback_onInterstitialAdClosed()
		{
		}

		public void callback_onInterstitialAdShowSucceeded()
		{
		}

		public void callback_onInterstitialAdShowFailed(string error)
		{
		}

		public void callback_onInterstitialAdClicked()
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

		public static SupersonicAndroid CreatePlugin()
		{
			return null;
		}

		private void Call(string method, params object[] args)
		{
		}

		private bool CallBool(string method, params object[] args)
		{
			return false;
		}

		public void Init(string appKey, string userId)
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
