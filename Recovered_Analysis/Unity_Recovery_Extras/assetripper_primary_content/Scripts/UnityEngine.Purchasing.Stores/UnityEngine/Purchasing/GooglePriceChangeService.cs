using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing;

internal class GooglePriceChangeService : IGooglePriceChangeService
{
	private IGoogleBillingClient m_BillingClient;

	private IQuerySkuDetailsService m_QuerySkuDetailsService;

	internal GooglePriceChangeService(IGoogleBillingClient billingClient, IQuerySkuDetailsService querySkuDetailsService)
	{
	}
}
