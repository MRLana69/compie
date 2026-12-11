using System;
using System.Collections.Generic;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Utils;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

internal class GooglePurchaseUpdatedListener : AndroidJavaProxy, IGooglePurchaseUpdatedListener
{
	private const string k_AndroidPurchaseListenerClassName = "com.android.billingclient.api.PurchasesUpdatedListener";

	private IGoogleLastKnownProductService m_LastKnownProductService;

	private IGooglePurchaseCallback m_GooglePurchaseCallback;

	private IGoogleCachedQuerySkuDetailsService m_GoogleCachedQuerySkuDetailsService;

	private IGooglePurchaseStateEnumProvider m_GooglePurchaseStateEnumProvider;

	private IGoogleQueryPurchasesService m_GoogleQueryPurchasesService;

	internal GooglePurchaseUpdatedListener(IGoogleLastKnownProductService googleLastKnownProductService, IGooglePurchaseCallback googlePurchaseCallback, IGoogleCachedQuerySkuDetailsService googleCachedQuerySkuDetailsService, IGooglePurchaseStateEnumProvider googlePurchaseStateEnumProvider, IGoogleQueryPurchasesService googleQueryPurchasesService = null)
		: base((string)null)
	{
	}

	public void SetGoogleQueryPurchaseService(IGoogleQueryPurchasesService googleFetchPurchases)
	{
	}

	[Preserve]
	private void onPurchasesUpdated(AndroidJavaObject billingResult, AndroidJavaObject javaPurchasesList)
	{
	}

	internal void OnPurchasesUpdated(IGoogleBillingResult result, IEnumerable<IAndroidJavaObjectWrapper> purchases)
	{
	}

	private void HandleResultOkCases(IGoogleBillingResult result, IEnumerable<IAndroidJavaObjectWrapper> purchases)
	{
	}

	private void HandleErrorCases(IGoogleBillingResult billingResult, IEnumerable<IAndroidJavaObjectWrapper> purchases)
	{
	}

	private void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult)
	{
	}

	private void HandleUserCancelledPurchaseFailure(IGoogleBillingResult billingResult, IEnumerable<GooglePurchase> googlePurchases)
	{
	}

	private void ApplyOnPurchases(IEnumerable<IAndroidJavaObjectWrapper> purchases, Action<GooglePurchase> action)
	{
	}

	private void ApplyOnPurchases(IEnumerable<IAndroidJavaObjectWrapper> purchases, IGoogleBillingResult billingResult, Action<GooglePurchase, string> action)
	{
	}

	private bool IsLastProrationModeDeferred()
	{
		return false;
	}

	private void OnPurchaseOk(GooglePurchase googlePurchase)
	{
	}

	private void OnDeferredProrationUpgradeDowngradeSubscriptionOk()
	{
	}

	private void OnPurchaseCancelled(IGoogleBillingResult billingResult)
	{
	}

	private void OnPurchaseCancelled(GooglePurchase googlePurchase)
	{
	}

	private void OnPurchaseAlreadyOwned(GooglePurchase googlePurchase)
	{
	}

	private void OnPurchaseFailed(GooglePurchase googlePurchase, string debugMessage)
	{
	}
}
