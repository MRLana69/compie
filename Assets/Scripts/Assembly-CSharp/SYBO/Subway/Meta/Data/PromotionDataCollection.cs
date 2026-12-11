using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class PromotionDataCollection
	{
		public PromotionData[] Promotions;

		public List<ScheduledPromotionData> AdHocPromotions;

		public List<UserCateredPromotionData> UserCateredPromotions;

		public List<ScheduledPromotionData> AllPromotions { get; private set; }

		public Dictionary<string, PromotionData> PromotionsMap { get; }

		public void CollectAllPromotions()
		{
		}

		public ScheduledPromotionData GetScheduledDataPromotion(string promotionId, bool activeOnly = true)
		{
			return null;
		}

		public bool HasActivePromotion(string promotionId)
		{
			return false;
		}

		public PromotionData GetPromotionData(string promotionDataId)
		{
			return null;
		}
	}
}
