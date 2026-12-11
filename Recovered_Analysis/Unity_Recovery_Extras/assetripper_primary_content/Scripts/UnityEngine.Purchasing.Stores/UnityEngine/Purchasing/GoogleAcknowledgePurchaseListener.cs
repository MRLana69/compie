using System;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class GoogleAcknowledgePurchaseListener : AndroidJavaProxy
{
	private const string k_AndroidAcknowledgePurchaseResponseListenerClassName = "com.android.billingclient.api.AcknowledgePurchaseResponseListener";

	private Action<ProductDefinition, GooglePurchase, IGoogleBillingResult> m_OnAcknowledgePurchaseResponse;

	private ProductDefinition m_Product;

	private GooglePurchase m_Purchase;

	internal GoogleAcknowledgePurchaseListener(ProductDefinition product, GooglePurchase purchase, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult> onAcknowledgePurchaseResponseAction)
		: base((string)null)
	{
	}

	[Preserve]
	private void onAcknowledgePurchaseResponse(AndroidJavaObject billingResult)
	{
	}
}
