using System.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class ScriptingStoreCallback : IStoreCallback
{
	private IStoreCallback m_ForwardTo;

	private IUtil m_Util;

	public ProductCollection products => null;

	public ScriptingStoreCallback(IStoreCallback forwardTo, IUtil util)
	{
	}

	public void OnSetupFailed(InitializationFailureReason reason)
	{
	}

	public void OnProductsRetrieved(List<ProductDescription> products)
	{
	}

	public void OnPurchaseSucceeded(string id, string receipt, string transactionID)
	{
	}

	public void OnAllPurchasesRetrieved(List<Product> purchasedProducts)
	{
	}

	public void OnPurchaseFailed(PurchaseFailureDescription desc)
	{
	}
}
