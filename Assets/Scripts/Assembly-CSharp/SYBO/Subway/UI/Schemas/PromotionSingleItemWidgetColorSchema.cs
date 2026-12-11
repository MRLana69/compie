using System;
using UnityEngine;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class PromotionSingleItemWidgetColorSchema : UIColorSchema
	{
		public RewardContainerColorData RewardColorData;

		public LabelFontData PriceFontData;

		public StripedBackgroundColorData BgColorData;

		public Color PriceRibbonColor;

		public StripedBackgroundColorData OwnedBgColorData;

		public LabelFontData LabelOwnedFontData;

		public Color OwnedRibbonColor;
	}
}
