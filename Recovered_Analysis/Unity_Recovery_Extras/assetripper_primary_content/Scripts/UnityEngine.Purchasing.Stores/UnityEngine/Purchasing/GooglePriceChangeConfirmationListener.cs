using System;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class GooglePriceChangeConfirmationListener : AndroidJavaProxy
{
	private const string k_AndroidPriceChangeConfirmationListenerClassName = "com.android.billingclient.api.PriceChangeConfirmationListener";

	private Action<IGoogleBillingResult> m_OnPriceChangeConfirmationResult;

	internal GooglePriceChangeConfirmationListener(Action<IGoogleBillingResult> onPriceChangeConfirmationResult)
		: base((string)null)
	{
	}

	[Preserve]
	private void onPriceChangeConfirmationResult(AndroidJavaObject javaBillingResult)
	{
	}
}
