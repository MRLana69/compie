namespace InAppPurchase.Internal
{
	public static class PurchaseResultExtension
	{
		public static PurchaseResult ToPurchaseResult(this InternalPurchaseResult internalPurchaseResult)
		{
			return PurchaseResult.Completed;
		}
	}
}
