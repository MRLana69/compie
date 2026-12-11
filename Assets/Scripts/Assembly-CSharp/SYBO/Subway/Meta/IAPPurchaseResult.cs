using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class IAPPurchaseResult
	{
		public PurchaseEventData.PurchaseStatus PurchaseStatus;

		public PurchaseError Error;

		public Product Product;
	}
}
