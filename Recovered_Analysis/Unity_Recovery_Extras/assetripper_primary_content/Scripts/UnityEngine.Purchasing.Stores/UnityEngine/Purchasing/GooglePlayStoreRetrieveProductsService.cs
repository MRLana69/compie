using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GooglePlayStoreRetrieveProductsService : IGooglePlayStoreRetrieveProductsService
{
	private IGooglePlayStoreService m_GooglePlayStoreService;

	private IGoogleFetchPurchases m_GoogleFetchPurchases;

	private IStoreCallback m_StoreCallback;

	private IGooglePlayConfigurationInternal m_GooglePlayConfigurationInternal;

	internal GooglePlayStoreRetrieveProductsService(IGooglePlayStoreService googlePlayStoreService, IGoogleFetchPurchases googleFetchPurchases, IGooglePlayConfigurationInternal googlePlayConfigurationInternal)
	{
	}

	public void SetStoreCallback(IStoreCallback storeCallback)
	{
	}

	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, bool wantPurchases = true)
	{
	}

	public void ResumeConnection()
	{
	}

	private static List<ProductDescription> MakePurchasesIntoProducts(List<ProductDescription> retrievedProducts, IEnumerable<Product> purchaseProducts)
	{
		return null;
	}
}
