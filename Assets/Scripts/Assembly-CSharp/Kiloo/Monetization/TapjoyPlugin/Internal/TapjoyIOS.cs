using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.TapjoyPlugin.Internal
{
	public class TapjoyIOS : MonoBehaviour, ITapjoyBridge
	{
		private const string CALLBACK_RECEIVER_NAME = "TapJoyIOSReceiver";

		[CompilerGenerated]
		private TapjoyConnectEvent m_onConnect;

		[CompilerGenerated]
		private TapjoyGetFullScreenAdSuccess m_onGetFullScreenAdSuccess;

		[CompilerGenerated]
		private TapjoyGetFullScreenAdFail m_onGetFullScreenAdFail;

		[CompilerGenerated]
		private TapjoySpendPointsEvent m_onSpendPoints;

		[CompilerGenerated]
		private TapjoySpendPointsErrorEvent m_onSpendPointsError;

		[CompilerGenerated]
		private TapjoyViewWillAppearEvent m_onViewWillAppear;

		[CompilerGenerated]
		private TapjoyViewDidAppearEvent m_onViewDidAppear;

		[CompilerGenerated]
		private TapjoyViewWillDisappearEvent m_onViewWillDisappear;

		[CompilerGenerated]
		private TapjoyViewDidDisappearEvent m_onViewDidDisappear;

		[CompilerGenerated]
		private TapjoyVideoCompleteEvent m_onVideoComplete;

		[CompilerGenerated]
		private TapjoyVideoStartEvent m_onVideoStart;

		[CompilerGenerated]
		private TapjoyVideoErrorEvent m_onVideoError;

		[CompilerGenerated]
		private TapjoyEarnedPointsEvent m_onEarnedPoints;

		[CompilerGenerated]
		private TapjoyGetPointsEvent m_onGetPoints;

		[CompilerGenerated]
		private TapjoyGetPointsErrorEvent m_onGetPointsError;

		[CompilerGenerated]
		private TapjoyGetOfferWallResponseEvent m_onGetOfferWallResponse;

		public event TapjoyConnectEvent onConnect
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

		public event TapjoyGetFullScreenAdSuccess onGetFullScreenAdSuccess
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

		public event TapjoyGetFullScreenAdFail onGetFullScreenAdFail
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

		public event TapjoySpendPointsEvent onSpendPoints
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

		public event TapjoySpendPointsErrorEvent onSpendPointsError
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

		public event TapjoyViewWillAppearEvent onViewWillAppear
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

		public event TapjoyViewDidAppearEvent onViewDidAppear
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

		public event TapjoyViewWillDisappearEvent onViewWillDisappear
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

		public event TapjoyViewDidDisappearEvent onViewDidDisappear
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

		public event TapjoyVideoCompleteEvent onVideoComplete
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

		public event TapjoyVideoStartEvent onVideoStart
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

		public event TapjoyVideoErrorEvent onVideoError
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

		public event TapjoyEarnedPointsEvent onEarnedPoints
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

		public event TapjoyGetPointsEvent onGetPoints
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

		public event TapjoyGetPointsErrorEvent onGetPointsError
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

		public event TapjoyGetOfferWallResponseEvent onGetOfferWallResponse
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

		private static void _tapjoyplugin_Initialize(string appID, string key)
		{
		}

		private static void _tapjoyplugin_GetFullScreenAd(string placement)
		{
		}

		private static void _tapjoyplugin_ShowFullScreenAd(string placement)
		{
		}

		private static void _tapjoyplugin_EnableDebugLogs(bool enabled)
		{
		}

		public void Initialize(string appID, string appKey)
		{
		}

		public void SetGdprConsent(bool consent)
		{
		}

		public void GetFullScreenAd(string placement)
		{
		}

		public void ShowFullScreenAd(string placement)
		{
		}

		public void GetOfferWall(string eventname)
		{
		}

		public void ShowOfferWall()
		{
		}

		public bool IsOfferWallReady()
		{
			return false;
		}

		public void GetPoints()
		{
		}

		public void SpendPoints(int amount)
		{
		}

		private void _callback_onConnect(string result)
		{
		}

		private void _callback_onGetFullScreenAdSuccess(string placement)
		{
		}

		private void _callback_onGetFullScreenAdFail(string placement)
		{
		}

		private void _callback_onSpendPoints(string amount)
		{
		}

		private void _callback_onSpendPointsError()
		{
		}

		private void _callback_onViewWillAppear(string viewType)
		{
		}

		private void _callback_onViewDidAppear(string viewType)
		{
		}

		private void _callback_onViewWillDisappear(string viewType)
		{
		}

		private void _callback_onViewDidDisappear(string viewType)
		{
		}

		private void _callback_onVideoAdCompleted()
		{
		}

		private void _callback_onVideoAdError(string error)
		{
		}

		public static TapjoyIOS CreatePlugin()
		{
			return null;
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
