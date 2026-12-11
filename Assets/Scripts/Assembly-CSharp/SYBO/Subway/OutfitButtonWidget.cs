using System;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class OutfitButtonWidget : NonConsumableItemSkinButton
	{
		public void SetData(OutfitData outfitData, Action<NonConsumableItemSkinButton> selectedCallback)
		{
		}

		protected override string GetNotificationPath(string itemId, string skinId)
		{
			return null;
		}
	}
}
