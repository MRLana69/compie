using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class BannerShopWidget : ShopWidget
	{
		[SerializeField]
		private TextMeshProLocalized _bannerText;

		protected override void RefreshWidget()
		{
		}
	}
}
