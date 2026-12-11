using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class NotEnoughEventCoinsSlice : Slice
	{
		[SerializeField]
		private MeshPreviewController _previewController;

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private TextMeshProLocalized _missingCoinsLocalized;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		private NotEnoughCurrencyStateInfo _stateInfo;

		private bool _boughtCurrency;

		private int _keyCost;

		private int _missingEventCoins;

		private Currency _currency;

		private PurchaseFlowController _purchaseFlowController;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		public override void PrepareShow()
		{
		}

		private string GetMissingCoinsText()
		{
			return null;
		}

		public void OnBuyMissingEventCoins()
		{
		}

		private void OnPurchased()
		{
		}

		private void OnPurchasedMainProduct()
		{
		}

		public void Close()
		{
		}
	}
}
