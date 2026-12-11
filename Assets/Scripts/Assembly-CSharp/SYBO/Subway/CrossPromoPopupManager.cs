using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class CrossPromoPopupManager
	{
		public void Initialize()
		{
		}

		public bool HasCrossPromotion(PopupPlacement placement)
		{
			return false;
		}

		public CrossPromotionPopupEntry GetCrossPromotionToShow(PopupPlacement placement)
		{
			return null;
		}

		public List<CrossPromotionPopupEntry> GetCrossPromotionsToShow(PopupPlacement placement, bool isMainMenuButton = false)
		{
			return null;
		}

		public CrossPromoStateInfo GetStateInfo(CrossPromotionPopupEntry crossPromoEntry)
		{
			return null;
		}

		public CrossPromotionPopupEntry GetEntryById(string id)
		{
			return null;
		}

		public bool GiveRewardIfApplicable(CrossPromotionPopupEntry entry)
		{
			return false;
		}

		private RewardItemData GetRewardForCrossPromotion(CrossPromotionPopupEntry entry)
		{
			return null;
		}

		public void MarkCrossPromoAsSeen(string id)
		{
		}

		public void MarkCrossPromoAsSeen(CrossPromotionPopupEntry entry)
		{
		}
	}
}
