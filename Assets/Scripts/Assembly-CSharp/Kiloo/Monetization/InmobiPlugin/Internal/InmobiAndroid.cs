using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.InmobiPlugin.Internal
{
	public class InmobiAndroid : MonoBehaviour, IInmobiPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "InmobiBridgeReceiver";

		private AndroidJavaObject _androidBridge;

		[CompilerGenerated]
		private InmobiCallback m_didCacheAd;

		[CompilerGenerated]
		private InmobiCallback m_didFailToLoadAd;

		[CompilerGenerated]
		private InmobiCallback m_didDismissAd;

		[CompilerGenerated]
		private InmobiCallback m_willShowAd;

		[CompilerGenerated]
		private InmobiCallback m_didClickAd;

		[CompilerGenerated]
		private InmobiCallback m_didCompleteIncentive;

		[CompilerGenerated]
		private InmobiCallback m_didInitSuccessfully;

		[CompilerGenerated]
		private InmobiCallback m_didFailToDisplayAd;

		public event InmobiCallback didCacheAd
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

		public event InmobiCallback didFailToLoadAd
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

		public event InmobiCallback didDismissAd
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

		public event InmobiCallback willShowAd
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

		public event InmobiCallback didClickAd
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

		public event InmobiCallback didCompleteIncentive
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

		public event InmobiCallback didInitSuccessfully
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

		public event InmobiCallback didFailToDisplayAd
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

		private void callback_didInitSuccessfully(string msg)
		{
		}

		private void callback_didCacheAd(string msg)
		{
		}

		private void callback_didFailToLoadAd(string msg)
		{
		}

		private void callback_didDismissAd(string msg)
		{
		}

		private void callback_willShowAd(string msg)
		{
		}

		private void callback_didCompleteIncentive(string msg)
		{
		}

		private void callback_onAdDisplayFailed(string msg)
		{
		}

		private void callback_didAdInteraction(string msg)
		{
		}

		public void Init(string accountId)
		{
		}

		public void CacheAd(string placementId)
		{
		}

		public void ShowAd(string placementId)
		{
		}

		public bool HasCachedAd(string placementId)
		{
			return false;
		}

		public static InmobiAndroid CreatePlugin()
		{
			return null;
		}

		private void TriggerEvent(InmobiCallback evt, string location)
		{
		}
	}
}
