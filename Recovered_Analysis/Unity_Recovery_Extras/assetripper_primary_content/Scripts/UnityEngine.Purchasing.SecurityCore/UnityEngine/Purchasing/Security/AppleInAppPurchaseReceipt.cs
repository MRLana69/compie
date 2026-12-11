using System;

namespace UnityEngine.Purchasing.Security;

public class AppleInAppPurchaseReceipt
{
	internal int quantity { set; }

	public string productID { get; internal set; }

	public string transactionID { get; internal set; }

	internal string originalTransactionIdentifier { set; }

	public DateTime purchaseDate { get; internal set; }

	internal DateTime originalPurchaseDate { set; }

	public DateTime subscriptionExpirationDate { get; internal set; }

	public DateTime cancellationDate { get; internal set; }

	public int isFreeTrial { get; internal set; }

	public int productType { get; internal set; }

	public int isIntroductoryPricePeriod { get; internal set; }
}
