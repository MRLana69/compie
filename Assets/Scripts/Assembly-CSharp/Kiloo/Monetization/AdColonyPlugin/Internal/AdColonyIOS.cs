using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.AdColonyPlugin.Internal
{
	public class AdColonyIOS : MonoBehaviour, IAdColonyPlatformBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "AdColonyBridgeReceiver";

		[CompilerGenerated]
		private Action m_onInitFinished;

		[CompilerGenerated]
		private Action<string> m_onCachingFailed;

		[CompilerGenerated]
		private Action<string> m_onCachingSuccess;

		[CompilerGenerated]
		private Action<bool> m_onReward;

		[CompilerGenerated]
		private Action m_onAdClosed;

		[CompilerGenerated]
		private Action m_onAdStarted;

		[CompilerGenerated]
		private Action m_onAdClicked;

		public event Action onInitFinished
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

		public event Action<string> onCachingFailed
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

		public event Action<string> onCachingSuccess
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

		public event Action<bool> onReward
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

		public event Action onAdClosed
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

		public event Action onAdStarted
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

		public event Action onAdClicked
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

		private static void _adcolonyplugin_configure(string appID, int zoneIDcount, string[] zoneIDs, bool debug)
		{
		}

		private static void _adcolonyplugin_playVideoAd(string zoneID)
		{
		}

		private static bool _adcolonyplugin_isVideoExpired(string zoneID)
		{
			return false;
		}

		private static void _adcolonyplugin_loadVideoAd(string zoneID)
		{
		}

		public void Configure(string appID, string[] zoneIDs)
		{
		}

		public void PlayVideoAd(string zoneID)
		{
		}

		public bool IsVideoExpired(string zoneID)
		{
			return false;
		}

		public void LoadAd(string zoneID)
		{
		}

		private void _callback_onInitFinished(string empty)
		{
		}

		private void _callback_onAdLoadedFailed(string cacheId)
		{
		}

		private void _callback_onAdLoadedSuccess(string cacheId)
		{
		}

		private void _callback_onAdStarted(string empty)
		{
		}

		private void _callback_onAdClosed(string empty)
		{
		}

		private void _callback_onAdClicked(string empty)
		{
		}

		public static AdColonyIOS CreatePlugin()
		{
			return null;
		}
	}
}
