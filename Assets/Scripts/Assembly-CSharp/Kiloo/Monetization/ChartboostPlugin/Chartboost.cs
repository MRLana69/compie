using System;
using System.Runtime.CompilerServices;
using Kiloo.Monetization.ChartboostPlugin.Internal;
using UnityEngine;

namespace Kiloo.Monetization.ChartboostPlugin
{
	public static class Chartboost
	{
		private const int MINIMUM_SUPPORTED_IOS_VERSION = 8;

		private static IChartboostPlatformBridge _platformBridge;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onCacheInterstitial;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onFailToLoadInterstitial;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onDismissInterstitial;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onCloseInterstitial;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onClickInterstitial;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onDisplayInterstitial;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onCacheRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onFailToLoadRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onDismissRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onCloseRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onClickRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onCompleteRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onDisplayRewardedVideo;

		[CompilerGenerated]
		private static ChartboostLocationCallback m_onWillDisplayVideo;

		[CompilerGenerated]
		private static Action<bool> m_onInitFinished;

		public static event ChartboostLocationCallback onCacheInterstitial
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

		public static event ChartboostLocationCallback onFailToLoadInterstitial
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

		public static event ChartboostLocationCallback onDismissInterstitial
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

		public static event ChartboostLocationCallback onCloseInterstitial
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

		public static event ChartboostLocationCallback onClickInterstitial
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

		public static event ChartboostLocationCallback onDisplayInterstitial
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

		public static event ChartboostLocationCallback onCacheRewardedVideo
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

		public static event ChartboostLocationCallback onFailToLoadRewardedVideo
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

		public static event ChartboostLocationCallback onDismissRewardedVideo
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

		public static event ChartboostLocationCallback onCloseRewardedVideo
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

		public static event ChartboostLocationCallback onClickRewardedVideo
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

		public static event ChartboostLocationCallback onCompleteRewardedVideo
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

		public static event ChartboostLocationCallback onDisplayRewardedVideo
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

		public static event ChartboostLocationCallback onWillDisplayVideo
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

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		private static void TriggerEvent(ChartboostLocationCallback evt, string location)
		{
		}

		private static bool IsInitialized()
		{
			return false;
		}

		public static bool IsSupportedOnPlatform()
		{
			return false;
		}

		public static void StartSession(string appId, string appSignature)
		{
		}

		public static void CacheInterstitial(string location)
		{
		}

		public static void ShowInterstitial(string location)
		{
		}

		public static bool HasCachedInterstitial(string location)
		{
			return false;
		}

		public static void SetShouldRequestInterstitial(bool val)
		{
		}

		public static void SetShouldDisplayInterstitial(bool val)
		{
		}

		public static void SetShouldRequestInterstitialsInFirstSession(bool val)
		{
		}

		public static void CacheRewardedVideo(string location)
		{
		}

		public static void ShowRewardedVideo(string location)
		{
		}

		public static bool HasCachedRewardedVideo(string location)
		{
			return false;
		}
	}
}
