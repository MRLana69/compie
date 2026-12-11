using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data.PromotionProcessing
{
	public abstract class BaseRandomPromotionStrategy : AbstractPromotionStrategy
	{
		private const int MIN_OFFER_START_OFFSET = -60;

		private SyboRandom _syboRandom;

		public BaseRandomPromotionStrategy(SyboRandom syboRandom)
		{
		}

		protected abstract void ChooseRandomProduct(ScheduledPromotionData promotionData, List<SalesData> activeSales, ResolvedPromotionProduct previousOfferedProduct = null);

		public override void ResolveProductSales(ScheduledPromotionData promotionData, List<SalesData> activeSales, TimeSlotStatus timeSlotStatus)
		{
		}

		private bool TryUseResolvedPromotion(ScheduledPromotionData promotionData, ResolvedPromotionInstance promotionInstance, List<SalesData> activeSales, out ResolvedPromotionProduct previousProduct)
		{
			previousProduct = null;
			return false;
		}

		protected SalesData ChooseRandomSale(List<SalesData> sales)
		{
			return null;
		}
	}
}
