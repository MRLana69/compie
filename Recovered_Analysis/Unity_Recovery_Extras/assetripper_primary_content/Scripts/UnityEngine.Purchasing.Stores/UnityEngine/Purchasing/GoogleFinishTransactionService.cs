using System;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class GoogleFinishTransactionService : IGoogleFinishTransactionService
{
	private IGoogleBillingClient m_BillingClient;

	private IGoogleQueryPurchasesService m_GoogleQueryPurchasesService;

	internal GoogleFinishTransactionService(IGoogleBillingClient billingClient, IGoogleQueryPurchasesService googleQueryPurchasesService)
	{
	}

	public void FinishTransaction(ProductDefinition product, string purchaseToken, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult, string> onConsume, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult> onAcknowledge)
	{
	}

	private static Func<GooglePurchase, bool> PurchaseToFinishTransaction(ProductDefinition product)
	{
		return null;
	}
}
