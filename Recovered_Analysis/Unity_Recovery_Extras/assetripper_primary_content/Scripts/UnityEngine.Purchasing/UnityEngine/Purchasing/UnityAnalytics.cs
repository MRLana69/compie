using System.Collections.Generic;

namespace UnityEngine.Purchasing;

internal class UnityAnalytics : IUnityAnalytics
{
	public void Transaction(string productId, decimal price, string currency, string receipt, string signature)
	{
	}

	public void CustomEvent(string name, Dictionary<string, object> data)
	{
	}
}
