using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class SkipSeasonTierPopup : Slice
	{
		[SerializeField]
		private PriceDisplay _skipPriceDisplay;

		private ISeasonHuntManager _seasonHuntManager;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		public override void PrepareShow()
		{
		}

		public void OnConfirmSkip()
		{
		}

		public void Close()
		{
		}

		private void HandlePurchaseConcluded(PurchaseEventData purchaseEventData)
		{
		}
	}
}
