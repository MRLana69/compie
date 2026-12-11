using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal interface IGooglePlayConfigurationInternal
{
	void NotifyInitializationConnectionFailed();

	void NotifyDeferredPurchase(IStoreCallback storeCallback, string productId, string receipt, string transactionId);

	void NotifyDeferredProrationUpgradeDowngradeSubscription(IStoreCallback storeCallback, string productId);

	bool IsFetchPurchasesAtInitializeSkipped();
}
