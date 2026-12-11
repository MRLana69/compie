using System;

namespace UnityEngine.Purchasing;

public interface IAppleExtensions : IStoreExtension
{
	string GetTransactionReceiptForProduct(Product product);

	void RestoreTransactions(Action<bool> callback);

	void RegisterPurchaseDeferredListener(Action<Product> callback);
}
