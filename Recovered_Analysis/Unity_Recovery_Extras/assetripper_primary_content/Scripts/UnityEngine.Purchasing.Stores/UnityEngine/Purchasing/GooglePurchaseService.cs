using System.Collections.Generic;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing;

internal class GooglePurchaseService : IGooglePurchaseService
{
	private IGoogleBillingClient m_BillingClient;

	private IGooglePurchaseCallback m_GooglePurchaseCallback;

	private IQuerySkuDetailsService m_QuerySkuDetailsService;

	internal GooglePurchaseService(IGoogleBillingClient billingClient, IGooglePurchaseCallback googlePurchaseCallback, IQuerySkuDetailsService querySkuDetailsService)
	{
	}

	public void Purchase(ProductDefinition product, Product oldProduct, GooglePlayProrationMode? desiredProrationMode)
	{
	}

	private void OnQuerySkuDetailsResponse(List<AndroidJavaObject> skus, ProductDefinition productToBuy, Product oldProduct, GooglePlayProrationMode? desiredProrationMode)
	{
	}

	private static void VerifyAndWarnIfMoreThanOneSku(List<AndroidJavaObject> skus, AndroidJavaObject sku)
	{
	}

	private void HandleBillingFlowResult(IGoogleBillingResult billingResult, AndroidJavaObject sku)
	{
	}
}
