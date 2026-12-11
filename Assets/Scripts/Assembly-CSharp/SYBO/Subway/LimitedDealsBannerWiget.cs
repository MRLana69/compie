using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class LimitedDealsBannerWiget : BannerShopWidget
	{
		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}
	}
}
