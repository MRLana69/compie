using UnityEngine;

namespace SYBO.Subway
{
	public class RewardItemWidgetSeparateText : RewardItemWidget
	{
		[SerializeField]
		private string _numberFormat;

		protected override void SetCurrencyText(BaseCurrencyVisuals currencyVisuals, int value)
		{
		}

		protected override void SetMultiplierText(int value)
		{
		}
	}
}
