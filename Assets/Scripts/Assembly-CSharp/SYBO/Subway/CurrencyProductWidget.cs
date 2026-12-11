using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurrencyProductWidget : ProductWidget
	{
		[SerializeField]
		private TextMeshProUGUI _ownedCurrencyText;

		private CurrencyType _currencyType;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		protected override void SetProductItemVisuals(ProductData product)
		{
		}

		private void HandleCurrencyUpdated(Currency currency, int delta, RewardOrigin origin = RewardOrigin.Default)
		{
		}
	}
}
