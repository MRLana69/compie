using System;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public class FakeGooglePlayStoreConfiguration : IGooglePlayConfiguration, IStoreConfiguration
{
	public void SetDeferredPurchaseListener(Action<Product> action)
	{
	}
}
