using System.Collections;
using System.Runtime.CompilerServices;
using AppRefresh;

namespace UI.Screens
{
	public static class FirstPurchaseBonusManager
	{
		private static bool _lastIsFirstPurchaseBonusActive;

		private static IEnumerator _stateCheckCoroutine;

		[CompilerGenerated]
		private static FirstPurchaseBonusBecameInactive m_onFirstPurchaseBonusBecameInactive;

		public static bool running { get; private set; }

		public static bool isFirstPurchaseBonusActive => false;

		public static bool isCollectingFirstPurchaseBonus => false;

		public static event FirstPurchaseBonusBecameInactive onFirstPurchaseBonusBecameInactive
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

		static FirstPurchaseBonusManager()
		{
		}

		public static void ResetFirstPurchaseBonus()
		{
		}

		public static void ActivateCollectState()
		{
		}

		public static void StartStateCheckCoroutine()
		{
		}

		private static void AppWillRefresh(RefreshType obj)
		{
		}

		private static void AppHasRefreshed(RefreshType obj)
		{
		}

		private static IEnumerator StateCheckCoroutine()
		{
			return null;
		}
	}
}
