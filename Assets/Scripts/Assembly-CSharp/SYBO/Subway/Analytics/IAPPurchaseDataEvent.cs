using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Analytics
{
	public class IAPPurchaseDataEvent : AnalyticsDataEvent
	{
		private const string TransactionStatus = "transaction_status";

		private const string InternalErrorCode = "internal_error_code";

		private const string ScreensBefore = "screens_before";

		private const string Currency = "currency";

		private const string ValueLocal = "value_local";

		private const string ProductType = "product_type";

		private const string ProductId = "product_id";

		private const string TransactionID = "transaction_id";

		private const string SalesID = "sales_id";

		private const string SalesType = "sales_type";

		private const int ScreensBeforeWanted = 3;

		private IAPPurchaseDataEventStatus _status;

		private ProductData _productData;

		private Product _product;

		private IAPPurchaseResult _purchaseResult;

		public IAPPurchaseDataEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent AsValid(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsSystemNotAvailable(IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsFailure(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsAlreadyCompleted(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsNonPossibleToValidate(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsValidationFailed(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsDeferredPurchase(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		public AnalyticsDataEvent AsDeferredPurchaseClaimed(ProductData productData, IAPPurchaseResult purchaseResult)
		{
			return null;
		}

		private void SetupParameters()
		{
		}

		private void AppendProductParameters()
		{
		}

		private void AppendProductDataParameters()
		{
		}
	}
}
