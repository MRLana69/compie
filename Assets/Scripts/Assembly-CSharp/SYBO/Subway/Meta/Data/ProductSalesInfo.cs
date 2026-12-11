namespace SYBO.Subway.Meta.Data
{
	public class ProductSalesInfo
	{
		public string SaleTimeSlotID { get; set; }

		public ProductData ReplacedProduct { get; set; }

		public Currency ReplacedPrice { get; set; }

		public float Discount { get; set; }

		public DiscountType DiscountType { get; set; }
	}
}
