using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data.PromotionProcessing
{
	public interface IPromotionResolutionStrategy
	{
		void ResolveProductSales(ScheduledPromotionData promotionData, List<SalesData> activeSales, TimeSlotStatus timeSlotStatus);
	}
}
