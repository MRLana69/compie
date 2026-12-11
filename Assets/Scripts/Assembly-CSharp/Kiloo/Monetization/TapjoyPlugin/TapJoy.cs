using System.Runtime.CompilerServices;
using Kiloo.Monetization.TapjoyPlugin.Internal;
using UnityEngine;

namespace Kiloo.Monetization.TapjoyPlugin
{
	public static class TapJoy
	{
		private enum TapJoyConnectionState
		{
			Connecting = 0,
			Connected = 1,
			Disconnected = 2
		}

		public const string INITIALIZE_SUCCESS_RETURN_VALUE = "success";

		private static TapJoyConnectionState _connectionState;

		private static ITapjoyBridge _platformBridge;

		private static bool _listenersAdded;

		[CompilerGenerated]
		private static TapjoyConnectEvent m_onInitializeFinished;

		[CompilerGenerated]
		private static TapjoyGetFullScreenAdSuccess m_onFullScreenAdSuccess;

		[CompilerGenerated]
		private static TapjoyGetFullScreenAdFail m_onFullScreenAdFail;

		[CompilerGenerated]
		private static TapjoyEarnedPointsEvent m_onEarnPoints;

		[CompilerGenerated]
		private static TapjoyGetPointsEvent m_onGetPoints;

		[CompilerGenerated]
		private static TapjoyGetPointsErrorEvent m_onGetPointsError;

		[CompilerGenerated]
		private static TapjoySpendPointsEvent m_onSpendPoints;

		[CompilerGenerated]
		private static TapjoySpendPointsErrorEvent m_onSpendPointsError;

		[CompilerGenerated]
		private static TapjoyViewWillAppearEvent m_onViewWillAppear;

		[CompilerGenerated]
		private static TapjoyViewDidAppearEvent m_onViewDidAppear;

		[CompilerGenerated]
		private static TapjoyViewWillDisappearEvent m_onViewWillDisappear;

		[CompilerGenerated]
		private static TapjoyViewDidDisappearEvent m_onViewDidDisappear;

		[CompilerGenerated]
		private static TapjoyVideoStartEvent m_onVideoStart;

		[CompilerGenerated]
		private static TapjoyVideoErrorEvent m_onVideoError;

		[CompilerGenerated]
		private static TapjoyVideoCompleteEvent m_onVideoComplete;

		[CompilerGenerated]
		private static TapjoyGetOfferWallResponseEvent m_onOfferWallResponse;

		public static bool isInitialized => false;

		public static event TapjoyConnectEvent onInitializeFinished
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

		public static event TapjoyGetFullScreenAdSuccess onFullScreenAdSuccess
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

		public static event TapjoyGetFullScreenAdFail onFullScreenAdFail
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

		public static event TapjoyEarnedPointsEvent onEarnPoints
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

		public static event TapjoyGetPointsEvent onGetPoints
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

		public static event TapjoyGetPointsErrorEvent onGetPointsError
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

		public static event TapjoySpendPointsEvent onSpendPoints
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

		public static event TapjoySpendPointsErrorEvent onSpendPointsError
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

		public static event TapjoyViewWillAppearEvent onViewWillAppear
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

		public static event TapjoyViewDidAppearEvent onViewDidAppear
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

		public static event TapjoyViewWillDisappearEvent onViewWillDisappear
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

		public static event TapjoyViewDidDisappearEvent onViewDidDisappear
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

		public static event TapjoyVideoStartEvent onVideoStart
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

		public static event TapjoyVideoErrorEvent onVideoError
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

		public static event TapjoyVideoCompleteEvent onVideoComplete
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

		public static event TapjoyGetOfferWallResponseEvent onOfferWallResponse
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

		public static bool IsSupportedOnPlatform()
		{
			return false;
		}

		public static void Initialize(string appId, string appKey)
		{
		}

		public static void GetFullScreenAd(string placement)
		{
		}

		public static void ShowFullScreenAd(string placement)
		{
		}

		public static void GetOfferWall(string eventname)
		{
		}

		public static void ShowOfferWall()
		{
		}

		public static bool IsOfferWallReady()
		{
			return false;
		}

		public static void GetPoints()
		{
		}

		public static void SpendPoints(int amount)
		{
		}

		private static void OnInitializeFinished(string result)
		{
		}

		private static void OnFullScreenAdSuccess(string placement)
		{
		}

		private static void OnFullScreenAdFail(string placement)
		{
		}

		private static void OnOfferWallResponse(string result)
		{
		}

		private static void OnEarnPoints(string amount)
		{
		}

		private static void OnGetPoints(string amount)
		{
		}

		private static void OnGetPointsError()
		{
		}

		private static void OnSpendPoints(string amount)
		{
		}

		private static void OnSpendPointsError()
		{
		}

		private static void OnViewWillAppear(string viewType)
		{
		}

		private static void OnViewDidAppear(string viewType)
		{
		}

		private static void OnViewWillDisappear(string viewType)
		{
		}

		private static void OnViewDidDisappear(string viewType)
		{
		}

		private static void OnVideoStart()
		{
		}

		private static void OnVideoError(string error)
		{
		}

		private static void OnVideoComplete()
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
