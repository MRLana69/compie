using UnityEngine.Purchasing.Utils;

namespace UnityEngine.Purchasing.Models;

internal class GooglePurchase
{
	public IAndroidJavaObjectWrapper javaPurchase;

	public int purchaseState;

	public string sku;

	public string orderId;

	public string receipt;

	public string signature;

	public string originalJson;

	public string purchaseToken;

	internal GooglePurchase(IAndroidJavaObjectWrapper purchase, AndroidJavaObject skuDetails)
	{
	}

	public virtual bool IsAcknowledged()
	{
		return false;
	}

	public virtual bool IsPurchased()
	{
		return false;
	}
}
