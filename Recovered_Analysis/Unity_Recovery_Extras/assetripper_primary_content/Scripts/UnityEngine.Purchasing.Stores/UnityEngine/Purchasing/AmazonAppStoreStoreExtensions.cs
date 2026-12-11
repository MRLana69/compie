using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public class AmazonAppStoreStoreExtensions : IAmazonExtensions, IStoreExtension, IAmazonConfiguration, IStoreConfiguration
{
	private AndroidJavaObject android;

	public string amazonUserId => null;

	public AmazonAppStoreStoreExtensions(AndroidJavaObject a)
	{
	}
}
