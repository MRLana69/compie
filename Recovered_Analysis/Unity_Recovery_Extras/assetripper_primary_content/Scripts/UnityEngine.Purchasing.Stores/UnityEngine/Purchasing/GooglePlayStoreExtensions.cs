using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GooglePlayStoreExtensions : IGooglePlayStoreExtensions, IStoreExtension, IGooglePlayStoreExtensionsInternal
{
	private IGooglePlayStoreService m_GooglePlayStoreService;

	private IGooglePlayStoreFinishTransactionService m_GooglePlayStoreFinishTransactionService;

	private IStoreCallback m_StoreCallback;

	internal GooglePlayStoreExtensions(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService googlePlayStoreFinishTransactionService)
	{
	}

	public void SetStoreCallback(IStoreCallback storeCallback)
	{
	}

	public bool IsPurchasedProductDeferred(Product product)
	{
		return false;
	}
}
