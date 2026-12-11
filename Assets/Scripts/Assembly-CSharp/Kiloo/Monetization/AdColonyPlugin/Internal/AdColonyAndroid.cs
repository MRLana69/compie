using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.AdColonyPlugin.Internal
{
	public class AdColonyAndroid : MonoBehaviour, IAdColonyPlatformBridge
	{
		private AndroidJavaObject _androidBridge;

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

		private T MakeNativeCall<T>(string call, params object[] args)
		{
			return default;
		}

		private void MakeNativeCall(string call, params object[] args)
		{
		}

		private void _callback_onInitFinished(string s)
		{
		}

		private void _callback_onRequestFilled(string cacheID)
		{
		}

		private void _callback_onRequestNotFilled(string cacheID)
		{
		}

		private void _callback_onReward(string success)
		{
		}

		private void _callback_onOpened(string s)
		{
		}

		private void _callback_onClosed(string s)
		{
		}

		private void _callback_onClicked(string s)
		{
		}

		public static AdColonyAndroid CreatePlugin()
		{
			return null;
		}
	}
}
