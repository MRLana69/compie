using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Analytics
{
	public class CurrencySpentEvent : AnalyticsDataEvent
	{
		private const string CurrencySpent = "currency_spent";

		private const string ProductType = "product_type";

		private const string ProductId = "product_id";

		private const string ItemQuantity = "item_quantity";

		public CurrencySpentEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(CurrencyType currencyType, int cost, int currentBalance, int currentBalanceInRun, string productType, string productId, int quantity)
		{
			return null;
		}

		public AnalyticsDataEvent Configure(ProductData productData, int currentBalance, int currentBalanceInRun)
		{
			return null;
		}
	}
}
