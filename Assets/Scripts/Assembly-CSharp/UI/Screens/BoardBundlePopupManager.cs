using System;
using System.Collections;
using System.Runtime.CompilerServices;
using InAppPurchase;
using Info;
using Kiloo.Common.Backend.PurchaseValidation;
using UnityEngine;

namespace UI.Screens
{
	public class BoardBundlePopupManager
	{
		public const string BUNDLE_TIER_01 = "com.kiloo.subwayboard.mumbai.bundletier1";

		public const string BUNDLE_TIER_02 = "com.kiloo.subwayboard.mumbai.bundletier2";

		public readonly string BUNDLE_BOARD;

		public readonly HoverboardThemes.ThemeIdentifier firstCustomSet;

		public readonly HoverboardThemes.ThemeIdentifier secondCustomSet;

		private readonly Boards.BoardId BOARD_TYPE;

		private const bool BOARD_BUNDLE_ACTIVE = false;

		private IEnumerator _startTimerCoroutine;

		private IEnumerator _endTimerCoroutine;

		private Action _onSuccess;

		private static BoardBundlePopupManager _instance;

		[CompilerGenerated]
		private Action m_onBoardBundleStartedHandler;

		[CompilerGenerated]
		private Action m_onBoardBundleExpiredHandler;

		public static BoardBundlePopupManager instance => null;

		public event Action onBoardBundleStartedHandler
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

		public event Action onBoardBundleExpiredHandler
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

		private BoardBundlePopupManager()
		{
		}

		public Boards.BoardId GetBoardType()
		{
			return Boards.BoardId.normal;
		}

		public void DebugModeChanged()
		{
		}

		public bool IsBoardBundleSaleActive()
		{
			return false;
		}

		public bool ShouldButtonBeVisible()
		{
			return false;
		}

		public string GetBundleIconName()
		{
			return null;
		}

		public long GetBoardBundleStartTimestamp()
		{
			return 0L;
		}

		public long GetBoardBundleExpireTimestamp()
		{
			return 0L;
		}

		public TimeSpan GetTimeLeft()
		{
			return default;
		}

		public void PurchaseBoardBundle(string productId, Action onSuccess)
		{
		}

		private void OnPurchaseFailedOrCancelled(string id, PurchaseResult result)
		{
		}

		private void OnPurchaseSuccess(string productid, bool wasrestored, IPurchaseValidationResult validationresult)
		{
		}

		private void StartTimer()
		{
		}

		private IEnumerator StartTimer(long endTime)
		{
			return null;
		}

		private IEnumerator ExpireTimer(long endTime)
		{
			return null;
		}

		private long GetCurrentTimestamp()
		{
			return 0L;
		}

		private static void LogErr(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
