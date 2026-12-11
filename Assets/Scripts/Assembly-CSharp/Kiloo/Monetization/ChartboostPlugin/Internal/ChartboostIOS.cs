using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.ChartboostPlugin.Internal
{
	public class ChartboostIOS : MonoBehaviour, IChartboostPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "ChartboostBridgeReceiver";

		[CompilerGenerated]
		private ChartboostLocationCallback m_didCacheInterstitial;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didFailToLoadInterstitial;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didDismissInterstitial;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didCloseInterstitial;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didClickInterstitial;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didDisplayInterstitial;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didCacheRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didFailToLoadRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didDismissRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didCloseRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didClickRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didCompleteRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_didDisplayRewardedVideo;

		[CompilerGenerated]
		private ChartboostLocationCallback m_willDisplayVideo;

		[CompilerGenerated]
		private Action<bool> m_onInitFinished;

		public event ChartboostLocationCallback didCacheInterstitial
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

		public event ChartboostLocationCallback didFailToLoadInterstitial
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

		public event ChartboostLocationCallback didDismissInterstitial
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

		public event ChartboostLocationCallback didCloseInterstitial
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

		public event ChartboostLocationCallback didClickInterstitial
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

		public event ChartboostLocationCallback didDisplayInterstitial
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

		public event ChartboostLocationCallback didCacheRewardedVideo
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

		public event ChartboostLocationCallback didFailToLoadRewardedVideo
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

		public event ChartboostLocationCallback didDismissRewardedVideo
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

		public event ChartboostLocationCallback didCloseRewardedVideo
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

		public event ChartboostLocationCallback didClickRewardedVideo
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

		public event ChartboostLocationCallback didCompleteRewardedVideo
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

		public event ChartboostLocationCallback didDisplayRewardedVideo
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

		public event ChartboostLocationCallback willDisplayVideo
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

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		private static void _chartboostplugin_startSession(string appId, string appSignature, string unityVersion)
		{
		}

		private static void _chartboostplugin_cacheInterstitial(string location)
		{
		}

		private static void _chartboostplugin_showInterstitial(string location)
		{
		}

		private static bool _chartboostplugin_hasCachedInterstitial(string location)
		{
			return false;
		}

		private static void _chartboostplugin_setShouldRequestInterstitial(bool val)
		{
		}

		private static void _chartboostplugin_setShouldDisplayInterstitial(bool val)
		{
		}

		private static void _chartboostplugin_setShouldRequestInterstitialsInFirstSession(bool val)
		{
		}

		private static void _chartboostplugin_setDebugLogEnabled(bool val)
		{
		}

		private static void _chartboostplugin_cacheRewardedVideo(string location)
		{
		}

		private static void _chartboostplugin_showRewardedVideo(string location)
		{
		}

		private static bool _chartboostplugin_hasCachedRewardedVideo(string location)
		{
			return false;
		}

		public void StartSession(string appId, string appSignature, bool consentGiven)
		{
		}

		public void CacheInterstitial(string location)
		{
		}

		public void ShowInterstitial(string location)
		{
		}

		public bool HasCachedInterstitial(string location)
		{
			return false;
		}

		public void SetShouldRequestInterstitial(bool val)
		{
		}

		public void SetShouldDisplayInterstitial(bool val)
		{
		}

		public void SetShouldRequestInterstitialsInFirstSession(bool val)
		{
		}

		public void CacheRewardedVideo(string location)
		{
		}

		public void ShowRewardedVideo(string location)
		{
		}

		public bool HasCachedRewardedVideo(string location)
		{
			return false;
		}

		private void callback_didCacheInterstitial(string msg)
		{
		}

		private void callback_didFailToLoadInterstitial(string msg)
		{
		}

		private void callback_didDismissInterstitial(string msg)
		{
		}

		private void callback_didCloseInterstitial(string msg)
		{
		}

		private void callback_didClickInterstitial(string msg)
		{
		}

		private void callback_didDisplayInterstitial(string msg)
		{
		}

		private void callback_didDisplayRewardedVideo(string msg)
		{
		}

		private void callback_didCacheRewardedVideo(string msg)
		{
		}

		private void callback_didFailToLoadRewardedVideo(string msg)
		{
		}

		private void callback_didDismissRewardedVideo(string msg)
		{
		}

		private void callback_didCloseRewardedVideo(string msg)
		{
		}

		private void callback_didClickRewardedVideo(string msg)
		{
		}

		private void callback_didCompleteRewardedVideo(string msg)
		{
		}

		private void callback_willDisplayVideo(string msg)
		{
		}

		private void callback_onInitFinished(string msg)
		{
		}

		public static ChartboostIOS CreatePlugin()
		{
			return null;
		}

		private void TriggerEvent(ChartboostLocationCallback evt, string location)
		{
		}
	}
}
