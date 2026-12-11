namespace UnityEngine.Purchasing;

internal class StoreListenerProxy : IInternalStoreListener
{
	private AnalyticsReporter m_Analytics;

	private IStoreListener m_ForwardTo;

	private IExtensionProvider m_Extensions;

	public StoreListenerProxy(IStoreListener forwardTo, AnalyticsReporter analytics, IExtensionProvider extensions)
	{
	}

	public void OnInitialized(IStoreController controller)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product i, PurchaseFailureReason p)
	{
	}
}
