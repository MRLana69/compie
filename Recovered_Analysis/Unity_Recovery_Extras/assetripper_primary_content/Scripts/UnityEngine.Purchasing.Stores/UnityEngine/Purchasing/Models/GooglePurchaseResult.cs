using System.Collections.Generic;

namespace UnityEngine.Purchasing.Models;

internal class GooglePurchaseResult
{
	internal GoogleBillingResponseCode m_ResponseCode;

	internal List<GooglePurchase> m_Purchases;

	internal GooglePurchaseResult(AndroidJavaObject purchaseResult, IGoogleCachedQuerySkuDetailsService cachedQuerySkuDetailsService)
	{
	}

	private void FillPurchases(AndroidJavaObject purchaseResult, IGoogleCachedQuerySkuDetailsService cachedQuerySkuDetailsService)
	{
	}
}
