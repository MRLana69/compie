namespace UnityEngine.Purchasing;

internal interface INativeAppleStore : INativeStore
{
	string appReceipt { get; }

	bool canMakePayments { get; }

	void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback);

	void RestoreTransactions();

	void AddTransactionObserver();

	string GetTransactionReceiptForProductId(string productId);

	void InterceptPromotionalPurchases();
}
