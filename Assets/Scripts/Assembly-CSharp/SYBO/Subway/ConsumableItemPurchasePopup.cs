using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ConsumableItemPurchasePopup : Slice
	{
		[SerializeField]
		private BaseRewardWidget _rewardWidget;

		[SerializeField]
		private ProductWidget _productWidget;

		[SerializeField]
		private UITimeIndicator _offerTimer;

		[SerializeField]
		private bool _autoCloseOnPurchase;

		private bool _autoClose;

		private PurchaseFlowController _purchaseFlowController;

		private RewardViewSystem _rewardViewSystem;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void ShowOfferTimer(string timeSlotId)
		{
		}

		private void SetupEventCoinsMiniBar(ProductData productData)
		{
		}

		private void OnTryToPurchase(ProductData productData)
		{
		}

		private void OnPurchaseSuccess()
		{
		}

		private void OnAdWatchSuccess(RewardItemData rewardItemData)
		{
		}

		private void HandleLastRewardShown()
		{
		}
	}
}
