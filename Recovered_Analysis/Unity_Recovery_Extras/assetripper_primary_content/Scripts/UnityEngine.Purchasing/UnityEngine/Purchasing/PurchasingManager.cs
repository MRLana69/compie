using System;
using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class PurchasingManager : IStoreCallback, IStoreController
{
	private IStore m_Store;

	private IInternalStoreListener m_Listener;

	private ILogger m_Logger;

	private TransactionLog m_TransactionLog;

	private string m_StoreName;

	private Action m_AdditionalProductsCallback;

	private Action<InitializationFailureReason> m_AdditionalProductsFailCallback;

	private bool initialized;

	public bool useTransactionLog { get; set; }

	public ProductCollection products { get; private set; }

	internal PurchasingManager(TransactionLog tDb, ILogger logger, IStore store, string storeName)
	{
	}

	public void InitiatePurchase(Product product)
	{
	}

	public void InitiatePurchase(Product product, string developerPayload)
	{
	}

	public void ConfirmPendingPurchase(Product product)
	{
	}

	public void OnPurchaseSucceeded(string id, string receipt, string transactionId)
	{
	}

	private void UpdateProductReceiptAndTrandsactionID(Product product, string receipt, string transactionId)
	{
	}

	public void OnAllPurchasesRetrieved(List<Product> purchasedProducts)
	{
	}

	private void HandlePurchaseRetrieved(Product product, Product purchasedProduct)
	{
	}

	private static void ClearProductReceipt(Product product)
	{
	}

	public void OnSetupFailed(InitializationFailureReason reason)
	{
	}

	public void OnPurchaseFailed(PurchaseFailureDescription description)
	{
	}

	public void OnProductsRetrieved(List<ProductDescription> products)
	{
	}

	private string CreateUnifiedReceipt(string rawReceipt, string transactionId)
	{
		return null;
	}

	private void ProcessPurchaseOnStart()
	{
	}

	private void ProcessPurchaseIfNew(Product product)
	{
	}

	private void CheckForInitialization()
	{
	}

	private bool HasAvailableProductsToPurchase(bool shouldLogUnavailableProducts = true)
	{
		return false;
	}

	public void Initialize(IInternalStoreListener listener, HashSet<ProductDefinition> products)
	{
	}
}
