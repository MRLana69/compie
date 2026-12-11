using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GooglePlayPurchaseCallback : IGooglePurchaseCallback
{
	private IStoreCallback m_StoreCallback;

	private IGooglePlayConfigurationInternal m_GooglePlayConfigurationInternal;

	public void SetStoreCallback(IStoreCallback storeCallback)
	{
	}

	public void SetStoreConfiguration(IGooglePlayConfigurationInternal configuration)
	{
	}

	public void OnPurchaseSuccessful(string sku, string receipt, string purchaseToken)
	{
	}

	public void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription)
	{
	}

	public void NotifyDeferredPurchase(string sku, string receipt, string purchaseToken)
	{
	}

	public void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku)
	{
	}
}
