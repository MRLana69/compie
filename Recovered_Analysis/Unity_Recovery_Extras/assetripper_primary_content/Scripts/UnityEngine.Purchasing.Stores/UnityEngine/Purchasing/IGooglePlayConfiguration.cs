using System;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public interface IGooglePlayConfiguration : IStoreConfiguration
{
	void SetDeferredPurchaseListener(Action<Product> action);
}
