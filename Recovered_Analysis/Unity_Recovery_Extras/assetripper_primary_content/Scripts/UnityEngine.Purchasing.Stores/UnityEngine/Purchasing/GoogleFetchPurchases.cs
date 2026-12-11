using System;
using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class GoogleFetchPurchases : IGoogleFetchPurchases
{
	private IGooglePlayStoreService m_GooglePlayStoreService;

	private IGooglePlayStoreFinishTransactionService m_TransactionService;

	private IStoreCallback m_StoreCallback;

	internal GoogleFetchPurchases(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService transactionService)
	{
	}

	public void SetStoreCallback(IStoreCallback storeCallback)
	{
	}

	public void FetchPurchases()
	{
	}

	public void FetchPurchases(Action<List<Product>> onQueryPurchaseSucceed)
	{
	}

	private List<Product> FillProductsWithPurchases(IEnumerable<GooglePurchase> purchases)
	{
		return null;
	}

	private void OnFetchedPurchase(List<GooglePurchase> purchases)
	{
	}
}
