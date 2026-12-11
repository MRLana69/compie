using System;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class PurchaseFlowController
	{
		private const float _thinkingOverlayTimeout = 60f;

		private RewardPlacement _rewardPlacement;

		private bool _showRewardViewAfterPurchase;

		private PurchaseEventData _currentPurchaseResult;

		private Action _onPurchaseSucceededCallback;

		private Action _onPurchaseFailedCallback;

		private bool _isThinking;

		private float _thinkingOverlayTimer;

		private bool _purchaseInProgress;

		private RewardOrigin _rewardOrigin;

		public bool ShouldUnpauseAfterFlow;

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		public void DoPurchase(ProductData productData, Action onPurchaseSucceeded = null, Action onPurchaseFailed = null, RewardOrigin origin = RewardOrigin.Default, RewardPlacement rewardPlacement = RewardPlacement.Store, bool showRewardViewAfterPurchase = true)
		{
		}

		private void UpdateOverlay(bool isThinking)
		{
		}

		public void EndPurchaseFlow(PurchaseEventData purchaseEventData, Action onPurchaseSucceeded = null, Action onPurchaseFailed = null)
		{
		}

		private void ConcludePurchaseSuccessfully()
		{
		}

		private void OnRewardShowDone()
		{
		}

		private void ShowOverlay()
		{
		}

		private void HideOverlay()
		{
		}
	}
}
