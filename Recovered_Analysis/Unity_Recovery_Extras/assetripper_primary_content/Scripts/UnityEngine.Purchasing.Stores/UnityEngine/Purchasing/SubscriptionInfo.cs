using System;
using UnityEngine.Purchasing.Security;

namespace UnityEngine.Purchasing;

public class SubscriptionInfo
{
	private Result is_subscribed;

	private Result is_expired;

	private Result is_cancelled;

	private Result is_free_trial;

	private Result is_auto_renewing;

	private Result is_introductory_price_period;

	private string productId;

	private DateTime purchaseDate;

	private DateTime subscriptionExpireDate;

	private DateTime subscriptionCancelDate;

	private TimeSpan remainedTime;

	private string introductory_price;

	private TimeSpan introductory_price_period;

	private long introductory_price_cycles;

	public SubscriptionInfo(AppleInAppPurchaseReceipt r, string intro_json)
	{
	}

	public Result isExpired()
	{
		return Result.True;
	}
}
