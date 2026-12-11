namespace UnityEngine.Purchasing;

internal class AnalyticsReporter
{
	private IUnityAnalytics m_Analytics;

	public AnalyticsReporter(IUnityAnalytics analytics)
	{
	}

	public void OnPurchaseSucceeded(Product product)
	{
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
	{
	}
}
