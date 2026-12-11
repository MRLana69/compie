using System;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GooglePlayConfiguration : IGooglePlayConfiguration, IStoreConfiguration, IGooglePlayConfigurationInternal
{
	private Action m_InitializationConnectionLister;

	private IGooglePlayStoreService m_GooglePlayStoreService;

	private Action<Product> m_DeferredPurchaseAction;

	private Action<Product> m_DeferredProrationUpgradeDowngradeSubscriptionAction;

	private bool m_FetchPurchasesAtInitialize;

	public GooglePlayConfiguration(IGooglePlayStoreService googlePlayStoreService)
	{
	}

	public void NotifyInitializationConnectionFailed()
	{
	}

	public void SetDeferredPurchaseListener(Action<Product> action)
	{
	}

	public void NotifyDeferredProrationUpgradeDowngradeSubscription(IStoreCallback storeCallback, string productId)
	{
	}

	public bool IsFetchPurchasesAtInitializeSkipped()
	{
		return false;
	}

	public void NotifyDeferredPurchase(IStoreCallback storeCallback, string productId, string receipt, string transactionId)
	{
	}
}
