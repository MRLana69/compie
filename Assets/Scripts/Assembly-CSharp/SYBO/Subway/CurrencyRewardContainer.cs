using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurrencyRewardContainer : ModularRewardContainer3D
	{
		private const string NamedCurrencyFormat = "{0} {1}";

		[SerializeField]
		private string _defaultAmountFormat;

		[SerializeField]
		private CurrencyImage _currencyImage;

		[SerializeField]
		private TextMeshProLocalized _currencyNameText;

		[SerializeField]
		private CurrencyImage _inLineCurrencyImage;

		[SerializeField]
		private bool _ignoreCustomCurrencyFormat;

		private string _currencyFormat;

		private CurrencyType _currencyType;

		private int _currencyValue;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private void SetCurrencyText(BaseCurrencyVisuals currencyVisuals, int value)
		{
		}

		private string OnSetCurrencyTextInternal()
		{
			return null;
		}

		private string OnSetCurrencyName()
		{
			return null;
		}

		private void SetCurrency(CurrencyType currencyType, int value, BaseCurrencyVisuals currencyVisuals)
		{
		}
	}
}
