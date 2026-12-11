using System;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class DynamicProductData : ProductData
	{
		public ScheduledPromotionData ContainerPromotion { get; set; }

		public DynamicProductData(ProductData template)
		{
		}

		public override bool MatchesSale(SalesData salesData)
		{
			return false;
		}
	}
}
