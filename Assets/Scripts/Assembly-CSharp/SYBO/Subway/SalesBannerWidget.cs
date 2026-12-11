using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SalesBannerWidget : PromotionBannerWidget
	{
		[SerializeField]
		private CurrencyType _currencyType;

		protected override ScheduledPromotionData FindValidPromotionData(ShopWidgetData data)
		{
			return null;
		}

		protected override ShopPromotionDisplayData GetPromotionDisplayData()
		{
			return null;
		}
	}
}
