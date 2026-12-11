using System;
using System.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Security;

namespace UnityEngine.Purchasing;

internal class AppleStoreImpl : JSONStore, IAppleExtensions, IStoreExtension, IAppleConfiguration, IStoreConfiguration
{
	private Action<Product> m_DeferredCallback;

	private Action m_RefreshReceiptError;

	private Action<string> m_RefreshReceiptSuccess;

	private Action<bool> m_RestoreCallback;

	private Action m_FetchStorePromotionOrderError;

	private Action<List<Product>> m_FetchStorePromotionOrderSuccess;

	private Action<Product> m_PromotionalPurchaseCallback;

	private Action m_FetchStorePromotionVisibilityError;

	private Action<string, AppleStorePromotionVisibility> m_FetchStorePromotionVisibilitySuccess;

	private UnityEngine.Purchasing.INativeAppleStore m_Native;

	private static IUtil util;

	private static AppleStoreImpl instance;

	private string products_json;

	public bool canMakePayments => false;

	public AppleStoreImpl(IUtil util)
	{
	}

	public void SetNativeStore(UnityEngine.Purchasing.INativeAppleStore apple)
	{
	}

	public string GetTransactionReceiptForProduct(Product product)
	{
		return null;
	}

	public override void OnProductsRetrieved(string json)
	{
	}

	public void RestoreTransactions(Action<bool> callback)
	{
	}

	public void RegisterPurchaseDeferredListener(Action<Product> callback)
	{
	}

	public void OnPurchaseDeferred(string productId)
	{
	}

	public void OnPromotionalPurchaseAttempted(string productId)
	{
	}

	public void OnTransactionsRestoredSuccess()
	{
	}

	public void OnTransactionsRestoredFail(string error)
	{
	}

	public void OnAppReceiptRetrieved(string receipt)
	{
	}

	public void OnAppReceiptRefreshedFailed()
	{
	}

	public void OnFetchStorePromotionOrderSucceeded(string productIds)
	{
	}

	public void OnFetchStorePromotionOrderFailed()
	{
	}

	public void OnFetchStorePromotionVisibilitySucceeded(string result)
	{
	}

	public void OnFetchStorePromotionVisibilityFailed()
	{
	}

	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}

	public override void OnPurchaseSucceeded(string id, string receipt, string transactionId)
	{
	}

	internal AppleReceipt getAppleReceiptFromBase64String(string receipt)
	{
		return null;
	}

	internal bool isValidPurchaseState(AppleReceipt appleReceipt, string id)
	{
		return false;
	}
}
