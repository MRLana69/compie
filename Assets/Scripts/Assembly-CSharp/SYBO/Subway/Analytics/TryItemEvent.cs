using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Analytics
{
	public abstract class TryItemEvent : AnalyticsDataEvent
	{
		private const string GameNo = "game_no";

		private const string PurchaseDiscountCurrency = "purchase_discounted_currency";

		private const string PurchaseDiscountValueLocal = "purchase_discounted_value_local";

		private const string PurchaseFullType = "purchase_full_type";

		private const string PurchaseFullPrice = "purchase_full_price";

		private string offeredEventName;

		private string claimedEventName;

		protected TryItemEvent(string name, string offeredEventName, string claimedEventName)
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(bool isPurchasePopup, bool didAccept, ProductData referenceProduct, ProductData discountProduct)
		{
			return null;
		}

		protected abstract string GetOfferedItem(ProductData product);

		protected abstract string GetPopupId(bool isPurchasePopup);
	}
}
