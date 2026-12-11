namespace UnityEngine.Purchasing;

public interface IStoreListener
{
	void OnInitializeFailed(InitializationFailureReason error);

	PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent);

	void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason);

	void OnInitialized(IStoreController controller, IExtensionProvider extensions);
}
