using System;

namespace UnityEngine.Purchasing.Security;

public class AppleReceipt
{
	public AppleInAppPurchaseReceipt[] inAppPurchaseReceipts;

	internal string bundleID { set; }

	internal string appVersion { set; }

	internal byte[] opaque { set; }

	internal byte[] hash { set; }

	internal string originalApplicationVersion { set; }

	internal DateTime receiptCreationDate { set; }
}
