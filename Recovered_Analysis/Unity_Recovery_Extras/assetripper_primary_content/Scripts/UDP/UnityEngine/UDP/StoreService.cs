using System;
using System.Collections.Generic;

namespace UnityEngine.UDP;

public class StoreService
{
	private static AndroidJavaClass serviceClass;

	private const string CHANNEL_SERVICE = "com.unity.udp.sdk.ChannelService";

	private const string UNITY_PLAYER = "com.unity3d.player.UnityPlayer";

	private const string APP_INFO = "com.unity.udp.sdk.AppInfo";

	private const string PURCHASE_INFO = "com.unity.udp.sdk.PurchaseInfo";

	public static string StoreName => null;

	public static void Initialize(IInitListener listener, AppInfo appInfo = null)
	{
	}

	public static void LicenseCheck(ILicensingListener licensingListener)
	{
	}

	[Obsolete]
	public static void Purchase(string productId, string gameOrderId, string developerPayload, IPurchaseListener listener)
	{
	}

	public static void Purchase(string productId, string developerPayload, IPurchaseListener listener)
	{
	}

	public static void QueryInventory(IPurchaseListener listener)
	{
	}

	public static void QueryInventory(List<string> productIds, IPurchaseListener listener)
	{
	}

	public static void ConsumePurchase(PurchaseInfo purchaseInfo, IPurchaseListener listener)
	{
	}

	public static void ConsumePurchase(List<PurchaseInfo> purchaseInfos, IPurchaseListener listener)
	{
	}

	public static void EnableDebugLogging(bool enable)
	{
	}

	public static void EnableDebugLogging(bool enable, string tag)
	{
	}

	internal static AndroidJavaObject javaArrayFromCS(string[] values)
	{
		return null;
	}

	internal static AndroidJavaObject javaArrayFromCSList(List<string> values)
	{
		return null;
	}

	private static AndroidJavaClass safetyServiceClass()
	{
		return null;
	}
}
