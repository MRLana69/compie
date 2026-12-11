using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data.PromotionProcessing
{
	public class RecurringPromotionStrategy : AbstractPromotionStrategy
	{
		public override void ResolveProductSales(ScheduledPromotionData promotionData, List<SalesData> activeSales, TimeSlotStatus timeSlotStatus)
		{
		}

		protected override bool IsInstanceActive(ScheduledPromotionData promotionData, ResolvedPromotionInstance promotionInstance, TimeSlotStatus timeSlotStatus)
		{
			return false;
		}
	}
}
