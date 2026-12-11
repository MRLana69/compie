using System;
using SYBO.Subway.Info;

namespace UI.Screens.StoreScreenInternal
{
	public class StoreEventFillerDealSaveData
	{
		public DateTime currentStoreFillerDealStartTime;

		public bool currentStoreFillerDealPurchased;

		public IngameShopItems.IngameShopItemType fillerDealType;

		public Characters.CharacterId fillerDealTokenType;

		public int fillerDealIndex;
	}
}
