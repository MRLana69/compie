using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Subway.Promotion;

namespace UI.Screens
{
	public class PromotionManager
	{
		private const string PromotionFolder = "Promotions";

		private IEnumerator _startTimerCoroutine;

		private IEnumerator _endTimerCoroutine;

		private bool promotionsLoaded;

		private PromotionDefinition currentPromotion;

		private static PromotionManager instance;

		[CompilerGenerated]
		private static Action m_onPromotionStartedHandler;

		[CompilerGenerated]
		private static Action m_onPromotionExpiredHandler;

		public static PromotionManager Instance => null;

		public bool IsCurrentPromotionActive => false;

		public static event Action onPromotionStartedHandler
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

		public static event Action onPromotionExpiredHandler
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

		private PromotionManager()
		{
		}

		public PromotionDefinition TryGetCurrentPromotion()
		{
			return null;
		}

		public void LoadPromotion(bool forceReload = false)
		{
		}

		public T TryGetCurrentPromotion<T>() where T : PromotionDefinition
		{
			return null;
		}

		private void OnPopupClosed(string window)
		{
		}

		public void OnPromotionPurchaseFailed()
		{
		}

		public void OnPromotionPurchaseSuccess()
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

		public void EnableCurrentPromotion(bool enable)
		{
		}

		public void DebugModeChanged()
		{
		}
	}
}
