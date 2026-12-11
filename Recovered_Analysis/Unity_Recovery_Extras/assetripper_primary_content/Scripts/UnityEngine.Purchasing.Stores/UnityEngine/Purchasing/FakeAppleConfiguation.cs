using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class FakeAppleConfiguation : IAppleConfiguration, IStoreConfiguration
{
	public bool canMakePayments => false;
}
