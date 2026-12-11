using System;
using System.Runtime.CompilerServices;
using Kiloo.Monetization.AdColonyPlugin.Internal;
using UnityEngine;

namespace Kiloo.Monetization.AdColonyPlugin
{
	public static class AdColony
	{
		private static IAdColonyPlatformBridge _platformBridge;

		private const int MINIMUM_SUPPORTED_ANDROID_API = 21;

		private const int MINIMUM_SUPPORTED_IOS_VERSION = 10;

		[CompilerGenerated]
		private static Action<bool> m_onAdReward;

		[CompilerGenerated]
		private static Action m_onAdClosed;

		[CompilerGenerated]
		private static Action m_onAdClicked;

		[CompilerGenerated]
		private static Action m_onAdStarted;

		[CompilerGenerated]
		private static Action<string> m_onCachingFailed;

		[CompilerGenerated]
		private static Action<string> m_onCachingSuccess;

		[CompilerGenerated]
		private static Action m_onInitFinished;

		public static event Action<bool> onAdReward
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

		public static event Action onAdClosed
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

		public static event Action onAdClicked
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

		public static event Action onAdStarted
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

		public static event Action<string> onCachingFailed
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

		public static event Action<string> onCachingSuccess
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

		public static event Action onInitFinished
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

		private static void OnInitializationFinished()
		{
		}

		private static void OnVideoRewardCallback(bool success)
		{
		}

		private static void OnAdClosedCallback()
		{
		}

		private static void OnAdStartedCallback()
		{
		}

		private static void OnAdCachingFailedCallback(string cacheID)
		{
		}

		private static void OnAdCachingSuccessCallback(string cacheID)
		{
		}

		private static bool CheckConfigured()
		{
			return false;
		}

		public static bool IsSupportedOnPlatform()
		{
			return false;
		}

		public static void Configure(string appID, string[] zoneIDs)
		{
		}

		public static void LoadVideoAd(string zoneID)
		{
		}

		public static void PlayVideoAd(string zoneID)
		{
		}

		public static bool IsVideoExpired(string zoneID)
		{
			return false;
		}
	}
}
