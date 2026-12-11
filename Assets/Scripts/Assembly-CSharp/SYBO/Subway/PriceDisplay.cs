using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PriceDisplay : MonoBehaviour
	{
		private const string FreeTextId = "free";

		private const string BuyKey = "ui.city.buy";

		[SerializeField]
		private TMP_Text _priceText;

		[SerializeField]
		private TextMeshProLocalized _priceTextLocalized;

		[SerializeField]
		private Image _currencyIcon;

		[SerializeField]
		private CurrencyImage _currencyImage;

		[SerializeField]
		private GameObject _buyWithAdsRoot;

		private Currency _currentCurrency;

		private string _lastPriceText;

		private UIItemVisualsSystem _itemVisualsSystem;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnProductFetched()
		{
		}

		public void SetPrice(Currency currency, bool shortenValue = false)
		{
		}

		public void SetTokenPrice(Currency currency, int currentTokens, string priceTextFormat = "{0}/{1}")
		{
		}

		public void ForcePriceText(Func<string> priceText, bool showIcon = false)
		{
		}

		public void HidePrice()
		{
		}

		private void SetPriceIAP(Currency currency)
		{
		}

		private void SetPriceAds()
		{
		}

		private void SetPriceGameCurrency(Currency currency, bool shortenValue = false)
		{
		}

		private void SetCurrencyIcon(Currency currency)
		{
		}

		private void SetCurrencyImage(Currency currency)
		{
		}

		private void SetIconVisible(bool visible)
		{
		}

		private void RefreshIAPPrice()
		{
		}

		private string GetFreeText()
		{
			return null;
		}

		private string GetBuyText()
		{
			return null;
		}

		private void SetTextUnlocalized(string text)
		{
		}

		private void SetTextLocalized(Func<string> textFunction)
		{
		}

		private string GetLastPriceText()
		{
			return null;
		}
	}
}
