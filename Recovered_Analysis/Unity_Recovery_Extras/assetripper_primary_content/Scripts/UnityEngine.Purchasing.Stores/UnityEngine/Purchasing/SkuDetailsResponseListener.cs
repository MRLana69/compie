using System;
using System.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Models;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class SkuDetailsResponseListener : AndroidJavaProxy
{
	private const string k_AndroidSkuDetailsResponseListenerClassName = "com.android.billingclient.api.SkuDetailsResponseListener";

	private Action<IGoogleBillingResult, List<AndroidJavaObject>> m_OnSkuDetailsResponse;

	private IUtil m_Util;

	internal SkuDetailsResponseListener(Action<IGoogleBillingResult, List<AndroidJavaObject>> onSkuDetailsResponseAction, IUtil util)
		: base((string)null)
	{
	}

	[Preserve]
	private void onSkuDetailsResponse(AndroidJavaObject billingResult, AndroidJavaObject skuDetails)
	{
	}
}
