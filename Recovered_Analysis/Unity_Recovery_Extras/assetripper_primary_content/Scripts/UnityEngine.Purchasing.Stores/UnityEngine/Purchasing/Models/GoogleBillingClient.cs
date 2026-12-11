using System;
using System.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing.Models;

internal class GoogleBillingClient : IGoogleBillingClient
{
	private AndroidJavaObject m_BillingClient;

	private string m_ObfuscatedAccountId;

	private string m_ObfuscatedProfileId;

	private IUtil m_Util;

	private static AndroidJavaClass GetSkuDetailsParamClass()
	{
		return null;
	}

	private static AndroidJavaClass GetBillingFlowParamClass()
	{
		return null;
	}

	private static AndroidJavaClass GetConsumeParamsClass()
	{
		return null;
	}

	private static AndroidJavaClass GetAcknowledgePurchaseParamsClass()
	{
		return null;
	}

	private static AndroidJavaClass GetBillingClientClass()
	{
		return null;
	}

	internal GoogleBillingClient(IGooglePurchaseUpdatedListener googlePurchaseUpdatedListener, IUtil util)
	{
	}

	public void StartConnection(IBillingClientStateListener billingClientStateListener)
	{
	}

	public AndroidJavaObject QueryPurchase(string skuType)
	{
		return null;
	}

	public void QuerySkuDetailsAsync(List<string> skus, string type, Action<IGoogleBillingResult, List<AndroidJavaObject>> onSkuDetailsResponseAction)
	{
	}

	public AndroidJavaObject LaunchBillingFlow(AndroidJavaObject sku, string oldSku, string oldPurchaseToken, GooglePlayProrationMode? prorationMode)
	{
		return null;
	}

	private AndroidJavaObject MakeBillingFlowParams(AndroidJavaObject sku, string oldSku, string oldPurchaseToken, GooglePlayProrationMode? prorationMode)
	{
		return null;
	}

	private AndroidJavaObject SetObfuscatedProfileIdIfNeeded(AndroidJavaObject billingFlowParams)
	{
		return null;
	}

	private AndroidJavaObject SetObfuscatedAccountIdIfNeeded(AndroidJavaObject billingFlowParams)
	{
		return null;
	}

	public void ConsumeAsync(string purchaseToken, ProductDefinition product, GooglePurchase googlePurchase, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult, string> onConsume)
	{
	}

	public void AcknowledgePurchase(string purchaseToken, ProductDefinition product, GooglePurchase googlePurchase, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult> onAcknowledge)
	{
	}
}
