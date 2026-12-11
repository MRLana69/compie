using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data.PromotionProcessing
{
	public class RandomNotOwnedPromotionStrategy : BaseRandomPromotionStrategy
	{
		public RandomNotOwnedPromotionStrategy(SyboRandom syboRandom)
			: base(null)
		{
		}

		protected override void ChooseRandomProduct(ScheduledPromotionData promotionData, List<SalesData> activeSales, ResolvedPromotionProduct previousOfferedProduct = null)
		{
		}
	}
}
