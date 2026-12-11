using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class PurchaseEventData
	{
		public enum PurchaseStatus
		{
			None = 0,
			InsufficientFunds = 1,
			Error = 2,
			Success = 3,
			AlreadyPurchased = 4,
			Deferred = 5
		}

		public PurchaseStatus Status { get; private set; }

		public PurchaseError Error { get; private set; }

		public ProductData Product { get; private set; }

		public Currency MissingCurrency { get; private set; }

		public static PurchaseEventData BuildSuccess(ProductData product)
		{
			return null;
		}

		public static PurchaseEventData BuildDeferred(ProductData product)
		{
			return null;
		}

		public static PurchaseEventData BuildFailure(ProductData product, PurchaseError error)
		{
			return null;
		}

		public static PurchaseEventData BuildAlreadyPurchased(ProductData product)
		{
			return null;
		}

		public static PurchaseEventData BuildInsufficientFunds(ProductData product, Currency missingCurrency)
		{
			return null;
		}
	}
}
