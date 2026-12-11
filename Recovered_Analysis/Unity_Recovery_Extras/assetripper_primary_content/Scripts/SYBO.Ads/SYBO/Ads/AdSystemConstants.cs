namespace SYBO.Ads;

public static class AdSystemConstants
{
	public enum AdUnitTypes
	{
		rewarded_video = 0,
		interstitial = 1
	}

	private const string AdConfigurationName = "AdConfiguration";

	private const string AdConfigurationAssetName = "AdConfiguration.asset";

	private const string AdAdapterListName = "AdAdapterList";

	private const string AdAdapterListAssetName = "AdAdapterList.asset";

	public static readonly string AdConfigurationResourcesPath;

	public static readonly string AdConfigurationAssetsPath;

	public static string AdAdapterListResourcesPath;

	public static string AdAdapterListAssetsPath;

	internal const string AdSystemAssemblyPrefix = "SYBO.Ads";

	public const string UnityVideoAdPrefabName = "UnityVideoPlayerTemplate";

	public static string UnityVideoPrefabResourcesPath;

	public const string DefaultAdvertisingId = "00000000-0000-0000-0000-000000000000";
}
