namespace UnityEngine.UDP.Analytics;

public class UdpAnalytics
{
	public static AnalyticsResult Transaction(string productionId, string price, string currency, string receipt, string cpOrderId)
	{
		return AnalyticsResult.kOk;
	}

	public static AnalyticsResult TransactionFailed(string productionId, string cpOrderId, string reason)
	{
		return AnalyticsResult.kOk;
	}

	public static AnalyticsResult PurchaseAttempt(string productionId, string uuid)
	{
		return AnalyticsResult.kOk;
	}

	private static AnalyticsResult dispatchEvent(object e)
	{
		return AnalyticsResult.kOk;
	}

	private static bool isInitialized()
	{
		return false;
	}
}
