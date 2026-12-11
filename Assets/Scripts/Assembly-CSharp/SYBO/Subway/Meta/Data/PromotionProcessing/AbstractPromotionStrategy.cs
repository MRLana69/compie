using System.Collections.Generic;

namespace SYBO.Subway.Meta.Data.PromotionProcessing
{
	public abstract class AbstractPromotionStrategy : IPromotionResolutionStrategy
	{
		private ProductDataCollection _productDataCollection;

		public void SetProductCollection(ProductDataCollection productCollection)
		{
		}

		public abstract void ResolveProductSales(ScheduledPromotionData promotionData, List<SalesData> activeSales, TimeSlotStatus timeSlotStatus);

		private void TryAddProductFromSale(List<ProductData> productsData, SalesData salesData, ScheduledPromotionData promotionData)
		{
		}

		protected virtual void TryAdd(SalesData productSale, ScheduledPromotionData promotionData, List<SalesData> activeSales)
		{
		}

		protected void SaveToProfile(ScheduledPromotionData promotionData)
		{
		}

		protected ResolvedPromotionInstance GetResolvedPromotionInstance(ScheduledPromotionData promotionData)
		{
			return null;
		}

		protected ProductData GetProduct(string productID)
		{
			return null;
		}

		protected bool ShouldSaveToProfile(ScheduledPromotionData promotionData, TimeSlotStatus timeSlotStatus)
		{
			return false;
		}

		protected virtual bool IsInstanceActive(ScheduledPromotionData promotionData, ResolvedPromotionInstance promotionInstance, TimeSlotStatus timeSlotStatus)
		{
			return false;
		}
	}
}
