using System;

namespace UnityEngine.Purchasing;

internal class FakeAppleExtensions : IAppleExtensions, IStoreExtension
{
	public void RestoreTransactions(Action<bool> callback)
	{
	}

	public void RegisterPurchaseDeferredListener(Action<Product> callback)
	{
	}

	public string GetTransactionReceiptForProduct(Product product)
	{
		return null;
	}
}
