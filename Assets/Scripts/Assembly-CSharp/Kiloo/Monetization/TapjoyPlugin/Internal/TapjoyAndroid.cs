using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Monetization.TapjoyPlugin.Internal
{
	public class TapjoyAndroid : MonoBehaviour, ITapjoyBridge
	{
		private const string SET_GDPR_CONSENT_METHOD_NAME = "setGdprConsent";

		private AndroidJavaObject _androidBridge;

		private const string CALLBACK_RECEIVER_NAME = "TapjoyAndroidReceiver";

		[CompilerGenerated]
		private TapjoyConnectEvent m_onConnect;

		[CompilerGenerated]
		private TapjoyGetFullScreenAdSuccess m_onGetFullScreenAdSuccess;

		[CompilerGenerated]
		private TapjoyGetFullScreenAdFail m_onGetFullScreenAdFail;

		[CompilerGenerated]
		private TapjoyViewDidAppearEvent m_onViewDidAppear;

		[CompilerGenerated]
		private TapjoyViewDidDisappearEvent m_onViewDidDisappear;

		[CompilerGenerated]
		private TapjoyVideoStartEvent m_onVideoStart;

		[CompilerGenerated]
		private TapjoyVideoErrorEvent m_onVideoError;

		[CompilerGenerated]
		private TapjoyVideoCompleteEvent m_onVideoComplete;

		[CompilerGenerated]
		private TapjoyEarnedPointsEvent m_onEarnedPoints;

		[CompilerGenerated]
		private TapjoyGetPointsEvent m_onGetPoints;

		[CompilerGenerated]
		private TapjoyGetPointsErrorEvent m_onGetPointsError;

		[CompilerGenerated]
		private TapjoySpendPointsEvent m_onSpendPoints;

		[CompilerGenerated]
		private TapjoySpendPointsErrorEvent m_onSpendPointsError;

		[CompilerGenerated]
		private TapjoyGetOfferWallResponseEvent m_onGetOfferWallResponse;

		[CompilerGenerated]
		private TapjoyViewWillAppearEvent m_onViewWillAppear;

		[CompilerGenerated]
		private TapjoyViewWillDisappearEvent m_onViewWillDisappear;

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

		private void _callback_onGetOfferWallResponse(string result)
		{
		}

		private void _callback_onGetPoints(string amount)
		{
		}

		private void _callback_onGetPointsError()
		{
		}

		private void _callback_onSpendPoints(string amount)
		{
		}

		private void _callback_onSpendPointsError()
		{
		}

		private void _callback_onEarnedPoints(string amount)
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

		private void _callback_onGetFullScreenAdSuccess(string placement)
		{
		}

		private void _callback_onGetFullScreenAdFail(string placement)
		{
		}

		private void _callback_onVideoStart()
		{
		}

		private void _callback_onVideoError(string error)
		{
		}

		private void _callback_onVideoComplete()
		{
		}

		public static TapjoyAndroid CreatePlugin()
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
