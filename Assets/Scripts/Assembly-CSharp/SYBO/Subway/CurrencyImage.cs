using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurrencyImage : DynamicImage
	{
		[SerializeField]
		private CurrencyType _currencyType;

		private bool _usePackIcon;

		private int _packValue;

		protected override void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SetCurrency(CurrencyType type)
		{
		}

		public void SetCurrencyAsPack(CurrencyType type, int value)
		{
		}

		private void SetCurrencyInternal(CurrencyType type)
		{
		}

		public void Cleanup()
		{
		}

		private Sprite GetSprite()
		{
			return null;
		}

		private void HandleCurrencyVisualsRefreshed(CurrencyType type)
		{
		}

		private void OnCurrencyRefreshed()
		{
		}
	}
}
