using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class GooglePlayStoreService : IGooglePlayStoreService
{
	private GoogleBillingConnectionState m_GoogleConnectionState;

	private int m_CurrentConnectionAttempts;

	private IGoogleBillingClient m_BillingClient;

	private IBillingClientStateListener m_BillingClientStateListener;

	private IQuerySkuDetailsService m_QuerySkuDetailsService;

	private Queue<ProductDescriptionQuery> m_ProductsToQuery;

	private Queue<Action<List<GooglePurchase>>> m_OnPurchaseSucceededQueue;

	private IGooglePurchaseService m_GooglePurchaseService;

	private IGoogleFinishTransactionService m_GoogleFinishTransactionService;

	private IGoogleQueryPurchasesService m_GoogleQueryPurchasesService;

	private IGooglePriceChangeService m_GooglePriceChangeService;

	private IGoogleLastKnownProductService m_GoogleLastKnownProductService;

	internal GooglePlayStoreService(IGoogleBillingClient billingClient, IQuerySkuDetailsService querySkuDetailsService, IGooglePurchaseService purchaseService, IGoogleFinishTransactionService finishTransactionService, IGoogleQueryPurchasesService queryPurchasesService, IBillingClientStateListener billingClientStateListener, IGooglePriceChangeService priceChangeService, IGoogleLastKnownProductService lastKnownProductService)
	{
	}

	private void InitConnectionWithGooglePlay()
	{
	}

	private void StartConnection()
	{
	}

	public void ResumeConnection()
	{
	}

	private void OnConnected()
	{
	}

	private void DequeueQueryProducts()
	{
	}

	private void DequeueFetchPurchases()
	{
	}

	private void OnDisconnected()
	{
	}

	private void AttemptReconnection()
	{
	}

	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action onRetrieveProductFailed)
	{
	}

	public void Purchase(ProductDefinition product)
	{
	}

	public void Purchase(ProductDefinition product, Product oldProduct, GooglePlayProrationMode? desiredProrationMode)
	{
	}

	public void FinishTransaction(ProductDefinition product, string purchaseToken, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult, string> onConsume, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult> onAcknowledge)
	{
	}

	public void FetchPurchases(Action<List<GooglePurchase>> onQueryPurchaseSucceed)
	{
	}
}
