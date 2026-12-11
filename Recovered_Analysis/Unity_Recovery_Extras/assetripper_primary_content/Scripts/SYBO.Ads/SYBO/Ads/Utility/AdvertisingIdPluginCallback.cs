using UnityEngine;

namespace SYBO.Ads.Utility;

public class AdvertisingIdPluginCallback : AndroidJavaProxy
{
	private Application.AdvertisingIdentifierCallback _callback;

	public AdvertisingIdPluginCallback(Application.AdvertisingIdentifierCallback callback)
		: base((string)null)
	{
	}

	public void OnResult(string advertisingId, bool trackingEnabled, string errorMsg)
	{
	}
}
