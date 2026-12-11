using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class GooglePlayStoreFinishTransactionService : IGooglePlayStoreFinishTransactionService
{
	private HashSet<string> m_ProcessedPurchaseToken;

	private IGooglePlayStoreService m_GooglePlayStoreService;

	private IStoreCallback m_StoreCallback;

	internal GooglePlayStoreFinishTransactionService(IGooglePlayStoreService googlePlayStoreService)
	{
	}

	public void SetStoreCallback(IStoreCallback storeCallback)
	{
	}

	public void FinishTransaction(ProductDefinition product, string purchaseToken)
	{
	}

	public void OnConsume(ProductDefinition product, GooglePurchase googlePurchase, IGoogleBillingResult billingResult, string purchaseToken)
	{
	}

	public void OnAcknowledge(ProductDefinition product, GooglePurchase googlePurchase, IGoogleBillingResult billingResult)
	{
	}

	public void HandleFinishTransaction(ProductDefinition product, GooglePurchase googlePurchase, IGoogleBillingResult billingResult, string purchaseToken)
	{
	}

	private void CallPurchaseSucceededUpdateReceipt(ProductDefinition product, GooglePurchase googlePurchase, string purchaseToken)
	{
	}

	private static bool IsResponseCodeInRecoverableState(IGoogleBillingResult billingResult)
	{
		return false;
	}
}
