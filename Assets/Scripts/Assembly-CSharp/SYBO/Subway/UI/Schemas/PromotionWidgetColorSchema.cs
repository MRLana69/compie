using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class PromotionWidgetColorSchema : BasePromoWidgetColorSchema
	{
		public DiscountBadgeColorData DiscountBadgeColorData;

		public TimerColorData TimerColorData;

		public LabelFontData PriceFontData;

		public LabelFontData InspectFontData;

		public Color PurchaseDisplayBackgroundColor;

		public Color RibbonBackgroundColor;

		public LabelFontData RibbonFontData;
	}
}
