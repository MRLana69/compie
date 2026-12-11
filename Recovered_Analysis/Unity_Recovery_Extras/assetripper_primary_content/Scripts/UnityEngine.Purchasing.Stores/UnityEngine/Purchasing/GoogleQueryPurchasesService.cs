using System;
using System.Collections.Generic;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class GoogleQueryPurchasesService : IGoogleQueryPurchasesService
{
	private IGoogleBillingClient m_BillingClient;

	private IGoogleCachedQuerySkuDetailsService m_CachedQuerySkuDetailsService;

	internal GoogleQueryPurchasesService(IGoogleBillingClient billingClient, IGoogleCachedQuerySkuDetailsService cachedQuerySkuDetailsService)
	{
	}

	public void QueryPurchases(Action<List<GooglePurchase>> onQueryPurchaseSucceed)
	{
	}

	private static void HandleOnQueryPurchaseReceived(Action<List<GooglePurchase>> onQueryPurchaseSucceed, List<GooglePurchase> googlePurchasesInSubs, List<GooglePurchase> googlePurchasesInApps)
	{
	}

	private GooglePurchaseResult QueryPurchasesWithSkuType(string skuType)
	{
		return null;
	}

	private void HandleGooglePurchaseResult(GooglePurchaseResult purchaseResult, Action<List<GooglePurchase>> onPurchaseResult)
	{
	}
}
