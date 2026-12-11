namespace SYBO.Subway.Analytics
{
	public enum IAPPurchaseDataEventStatus
	{
		CannotValidate = 0,
		TransactionValidated = 1,
		TransactionNotValidated = 2,
		TransactionCancelledByUser = 3,
		TransactionCancelledBySystem = 4,
		PurchaseAlreadyCompleted = 5,
		PurchaseDeferred = 6,
		PurchaseDeferredClaimed = 7,
		SystemNotAvailable = 8
	}
}
