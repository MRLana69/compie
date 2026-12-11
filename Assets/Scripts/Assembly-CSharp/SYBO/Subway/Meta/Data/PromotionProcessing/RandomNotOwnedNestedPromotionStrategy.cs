using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data.PromotionProcessing
{
	public class RandomNotOwnedNestedPromotionStrategy : RandomNotOwnedPromotionStrategy
	{
		public RandomNotOwnedNestedPromotionStrategy(SyboRandom syboRandom)
			: base(null)
		{
		}

		public override void ResolveProductSales(ScheduledPromotionData promotionData, List<SalesData> activeSales, TimeSlotStatus timeSlotStatus)
		{
		}

		private void PopulateProductsFromNestedPromotions(ScheduledPromotionData promotionData)
		{
		}

		protected override void TryAdd(SalesData productSale, ScheduledPromotionData promotionData, List<SalesData> activeSales)
		{
		}
	}
}
