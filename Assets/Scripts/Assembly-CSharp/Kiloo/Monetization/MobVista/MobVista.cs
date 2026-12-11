using System.Runtime.CompilerServices;
using Kiloo.Monetization.MobVista.Internal;
using UnityEngine;

namespace Kiloo.Monetization.MobVista
{
	public class MobVista
	{
		private static IMobVistaPlatformBridge _platformBridge;

		private const int UNSUPPORTED_ANDROID_API = 21;

		[CompilerGenerated]
		private static MobVistaVideoShowEvent m_onVideoShow;

		[CompilerGenerated]
		private static MobVistaVideoAdShowFailedEvent m_onVideoAdShowFailed;

		[CompilerGenerated]
		private static MobVistaVideoAdCloseEvent m_onVideoAdClose;

		[CompilerGenerated]
		private static MobVistaVideoAdCloseEvent m_onVideoAdWatched;

		[CompilerGenerated]
		private static MobVistaVideoLoadFailedEvent m_onVideoLoadFailed;

		[CompilerGenerated]
		private static MobVistaVideoLoaded m_onVideoLoaded;

		[CompilerGenerated]
		private static MobVistaVideoAdClicked m_onVideoAdClicked;

		[CompilerGenerated]
		private static MobVistaVideoShowEvent m_onInterstitialShow;

		[CompilerGenerated]
		private static MobVistaVideoAdShowFailedEvent m_onInterstitialAdShowFailed;

		[CompilerGenerated]
		private static MobVistaVideoAdCloseEvent m_onInterstitialAdClose;

		[CompilerGenerated]
		private static MobVistaVideoAdCloseEvent m_onInterstitialAdWatched;

		[CompilerGenerated]
		private static MobVistaVideoLoadFailedEvent m_onInterstitialLoadFailed;

		[CompilerGenerated]
		private static MobVistaVideoLoaded m_onInterstitialLoaded;

		[CompilerGenerated]
		private static MobVistaVideoAdClicked m_onInterstitialAdClicked;

		public static bool isSupportedOnPlatform => false;

		public static bool isInterstitialSupportedOnPlatform => false;

		public static event MobVistaVideoShowEvent onVideoShow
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

		public static event MobVistaVideoAdShowFailedEvent onVideoAdShowFailed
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

		public static event MobVistaVideoAdCloseEvent onVideoAdClose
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

		public static event MobVistaVideoAdCloseEvent onVideoAdWatched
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

		public static event MobVistaVideoLoadFailedEvent onVideoLoadFailed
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

		public static event MobVistaVideoLoaded onVideoLoaded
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

		public static event MobVistaVideoAdClicked onVideoAdClicked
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

		public static event MobVistaVideoShowEvent onInterstitialShow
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

		public static event MobVistaVideoAdShowFailedEvent onInterstitialAdShowFailed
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

		public static event MobVistaVideoAdCloseEvent onInterstitialAdClose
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

		public static event MobVistaVideoAdCloseEvent onInterstitialAdWatched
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

		public static event MobVistaVideoLoadFailedEvent onInterstitialLoadFailed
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

		public static event MobVistaVideoLoaded onInterstitialLoaded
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

		public static event MobVistaVideoAdClicked onInterstitialAdClicked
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

		private static IMobVistaPlatformBridge CreateInitializedPlatformBridge(string appId, string sdkKey)
		{
			return null;
		}

		public static void Initialize(string appId, string sdkKey)
		{
		}

		private static void SetupEventListeners()
		{
		}

		private static void UpdateDebugLogsState()
		{
		}

		public static void LoadFullScreenAd(string placementId)
		{
		}

		public static void ShowFullScreenAd(string placementId)
		{
		}

		public static bool IsFullScreenAdLoaded(string placementId)
		{
			return false;
		}

		public static void LoadInterstitialAd(string placementId)
		{
		}

		public static void ShowInterstitialAd(string placementId)
		{
		}

		public static bool IsInterstitialAdLoaded(string placementId)
		{
			return false;
		}

		private static void OnVideoLoaded(string cacheID)
		{
		}

		private static void OnVideoShow(string cacheID)
		{
		}

		private static void OnVideoAdClose(string cacheID)
		{
		}

		private static void OnVideoAdWatched(string cacheID)
		{
		}

		private static void OnVideoLoadFailed(string cacheID)
		{
		}

		private static void OnVideoAdShowFailed(string cacheID)
		{
		}

		private static void OnVideoAdClicked(string unitId)
		{
		}

		private static void OnInterstitialLoaded(string cacheID)
		{
		}

		private static void OnInterstitialShow(string cacheID)
		{
		}

		private static void OnInterstitialAdClose(string cacheID)
		{
		}

		private static void OnInterstitialAdWatched(string cacheID)
		{
		}

		private static void OnInterstitialLoadFailed(string cacheID)
		{
		}

		private static void OnInterstitialAdShowFailed(string cacheID)
		{
		}

		private static void OnInterstitialAdClicked(string unitId)
		{
		}

		private static void LogError(string msg, Object context = null)
		{
		}

		private static void LogWarning(string msg, Object context = null)
		{
		}

		private static void Log(string msg, Object context = null)
		{
		}
	}
}
