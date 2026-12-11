using System;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	[Serializable]
	public class ShopEventContainerCellAppearancePayload
	{
		public Color fillTopColor;

		public Color fillBottomColor;

		public Color titleColor;

		public Color titleEffectColor;

		public Color subtitleColor;

		public Color subtitleEffectColor;

		public Color boardThemeColor;

		public Color boardThemeEffectColor;

		public Color bannerColorTop;

		public Color bannerColorBottom;

		public Color bannerTextColor;

		public bool canBeWide;

		public StoreEventContainerSmall.EventCellButtonAction buttonAction;

		public string popupID;

		public int cellPriority;
	}
}
