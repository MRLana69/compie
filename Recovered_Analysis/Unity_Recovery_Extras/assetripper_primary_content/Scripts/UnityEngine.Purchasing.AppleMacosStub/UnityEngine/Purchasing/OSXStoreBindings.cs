namespace UnityEngine.Purchasing;

internal class OSXStoreBindings : INativeStore
{
	public string appReceipt => null;

	public bool canMakePayments => false;

	public void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback)
	{
	}

	public void RestoreTransactions()
	{
	}

	public void AddTransactionObserver()
	{
	}

	public void RetrieveProducts(string json)
	{
	}

	public void Purchase(string productJSON, string developerPayload)
	{
	}

	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	public string GetTransactionReceiptForProductId(string productId)
	{
		return null;
	}

	public void InterceptPromotionalPurchases()
	{
	}
}
