using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Stores.Util;

namespace UnityEngine.Purchasing;

internal class QuerySkuDetailsService : IQuerySkuDetailsService
{
	private IGoogleBillingClient m_BillingClient;

	private IGoogleCachedQuerySkuDetailsService m_GoogleCachedQuerySkuDetailsService;

	private ISkuDetailsConverter m_SkuDetailsConverter;

	private IRetryPolicy m_RetryPolicy;

	internal QuerySkuDetailsService(IGoogleBillingClient billingClient, IGoogleCachedQuerySkuDetailsService googleCachedQuerySkuDetailsService, ISkuDetailsConverter skuDetailsConverter, IRetryPolicy retryPolicy)
	{
	}

	public void QueryAsyncSku(ProductDefinition product, Action<List<AndroidJavaObject>> onSkuDetailsResponse)
	{
	}

	public void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onSkuDetailsResponse)
	{
	}

	public void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse)
	{
	}

	private void QueryAsyncSkuWithRetries(IReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse, Action retryQuery)
	{
	}

	private bool ShouldRetryQuery(IEnumerable<ProductDefinition> requestedProducts, ISkuDetailsQueryResponse queryResponse)
	{
		return false;
	}

	private bool AreAllSkuDetailsCached(IEnumerable<ProductDefinition> products)
	{
		return false;
	}

	private IEnumerable<AndroidJavaObject> GetCachedSkuDetails(IEnumerable<ProductDefinition> products)
	{
		return null;
	}

	private void QueryInAppsAsync(IEnumerable<ProductDefinition> products, ISkuDetailsResponseConsolidator consolidator)
	{
	}

	private void QuerySubsAsync(IEnumerable<ProductDefinition> products, ISkuDetailsResponseConsolidator consolidator)
	{
	}

	private void QuerySkuDetails(List<string> skus, string type, ISkuDetailsResponseConsolidator consolidator)
	{
	}
}
