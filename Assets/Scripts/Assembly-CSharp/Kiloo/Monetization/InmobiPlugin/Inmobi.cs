using System.Runtime.CompilerServices;
using Kiloo.Monetization.InmobiPlugin.Internal;
using UnityEngine;

namespace Kiloo.Monetization.InmobiPlugin
{
	public static class Inmobi
	{
		private static IInmobiPlatformBridge _platformBridge;

		[CompilerGenerated]
		private static InmobiCallback m_onCacheAd;

		[CompilerGenerated]
		private static InmobiCallback m_onFailToLoadAd;

		[CompilerGenerated]
		private static InmobiCallback m_onDismissAd;

		[CompilerGenerated]
		private static InmobiCallback m_willShowAd;

		[CompilerGenerated]
		private static InmobiCallback m_onCompleteIncentive;

		[CompilerGenerated]
		private static InmobiCallback m_onInitSuccessfully;

		[CompilerGenerated]
		private static InmobiCallback m_onFailToDisplayAd;

		public static event InmobiCallback onCacheAd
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

		public static event InmobiCallback onFailToLoadAd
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

		public static event InmobiCallback onDismissAd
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

		public static event InmobiCallback willShowAd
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

		public static event InmobiCallback onCompleteIncentive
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

		public static event InmobiCallback onInitSuccessfully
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

		public static event InmobiCallback onFailToDisplayAd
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

		private static void LogError(string msg, Object context = null)
		{
		}

		private static void LogWarning(string msg, Object context = null)
		{
		}

		private static void Log(string msg, Object context = null)
		{
		}

		private static void TriggerEvent(InmobiCallback evt, string data)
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

		public static void Initialize(string accountId)
		{
		}

		public static void CacheAd(string placementId)
		{
		}

		public static void ShowAd(string placementId)
		{
		}

		public static bool HasCachedAd(string placementId)
		{
			return false;
		}
	}
}
