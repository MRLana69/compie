using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CoinDoublerShopWidget : ShopWidget
	{
		[SerializeField]
		private ProductWidget _productWidget;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}
	}
}
