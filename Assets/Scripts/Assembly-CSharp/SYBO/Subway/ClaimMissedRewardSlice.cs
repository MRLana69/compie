using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class ClaimMissedRewardSlice : Slice
	{
		[SerializeField]
		private PriceDisplay _skipPriceDisplay;

		[SerializeField]
		private SYBOButton _payWithCurrencyButton;

		[SerializeField]
		private GameObject _infoButton;

		[SerializeField]
		private List<ModularRewardWidget> _rewardWidgets;

		[SerializeField]
		private AdsButtonWidget _adsButton;

		private ClaimMissedRewardStateInfo _stateInfo;

		private Currency _regularPrice;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void HandleTryPayWithCurrency()
		{
		}

		private void HandleAdSuccess()
		{
		}

		private void HandlePurchaseFlowComplete(bool success)
		{
		}

		private void ReportSuccessfulClaim(bool claimedWithAds)
		{
		}

		private void HandleLastRewardShown()
		{
		}

		public void HandleInfoButtonClicked()
		{
		}
	}
}
