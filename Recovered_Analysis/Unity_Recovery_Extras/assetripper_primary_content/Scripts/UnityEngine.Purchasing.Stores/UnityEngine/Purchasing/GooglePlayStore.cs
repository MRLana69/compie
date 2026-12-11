using System.Collections.ObjectModel;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GooglePlayStore : AbstractStore
{
	private IGooglePlayStoreRetrieveProductsService m_RetrieveProductsService;

	private IGooglePlayStorePurchaseService m_StorePurchaseService;

	private IGoogleFetchPurchases m_FetchPurchases;

	private IGooglePlayStoreFinishTransactionService m_FinishTransactionService;

	private IGooglePurchaseCallback m_GooglePurchaseCallback;

	private IGooglePlayStoreExtensionsInternal m_GooglePlayStoreExtensions;

	private IGooglePlayConfigurationInternal m_GooglePlayConfigurationInternal;

	private IUtil m_Util;

	private bool m_HasInitiallyRetrievedProducts;

	public GooglePlayStore(IGooglePlayStoreRetrieveProductsService retrieveProductsService, IGooglePlayStorePurchaseService storePurchaseService, IGoogleFetchPurchases fetchPurchases, IGooglePlayStoreFinishTransactionService transactionService, IGooglePurchaseCallback googlePurchaseCallback, IGooglePlayConfigurationInternal googlePlayConfigurationInternal, IGooglePlayStoreExtensionsInternal googlePlayStoreExtensions, IUtil util)
	{
	}

	public override void Initialize(IStoreCallback callback)
	{
	}

	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
	{
	}

	private bool ShouldFetchPurchasesNext()
	{
		return false;
	}

	public override void Purchase(ProductDefinition product, string dummy)
	{
	}

	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	public void OnPause(bool isPaused)
	{
	}
}
