using System;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class GoogleConsumeResponseListener : AndroidJavaProxy
{
	private const string k_AndroidConsumeResponseListenerClassName = "com.android.billingclient.api.ConsumeResponseListener";

	private ProductDefinition m_Product;

	private GooglePurchase m_Purchase;

	private Action<ProductDefinition, GooglePurchase, IGoogleBillingResult, string> m_OnConsumeResponse;

	internal GoogleConsumeResponseListener(ProductDefinition product, GooglePurchase purchase, Action<ProductDefinition, GooglePurchase, IGoogleBillingResult, string> onConsumeResponseAction)
		: base((string)null)
	{
	}

	[Preserve]
	private void onConsumeResponse(AndroidJavaObject billingResult, string purchaseToken)
	{
	}
}
