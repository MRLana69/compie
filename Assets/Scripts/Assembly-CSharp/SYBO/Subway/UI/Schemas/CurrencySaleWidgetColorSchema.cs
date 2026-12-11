using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class CurrencySaleWidgetColorSchema : BasePromoWidgetColorSchema
	{
		public Color BannerBg;

		public Color BannerText;

		public Color PurchasedBannerBg;

		public Color PurchasedBannerText;

		public Color ProductText;

		public Color DiscountProductText;

		public Color CrossingOut;

		public LabelFontData PriceFontData;

		public LabelFontData InspectFontData;

		public Color PurchaseDisplayBackgroundColor;

		public Color HeadlineText;

		public Color DescriptionText;

		public TimerColorData TimerColorData;
	}
}
