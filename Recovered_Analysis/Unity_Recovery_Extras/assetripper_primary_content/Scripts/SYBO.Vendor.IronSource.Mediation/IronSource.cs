using System;

public class IronSource : IronSourceIAgent
{
	private IronSourceIAgent _platformAgent;

	private static IronSource _instance;

	public static string UNITY_PLUGIN_VERSION;

	private static bool isUnsupportedPlatform;

	public static IronSource Agent => null;

	private IronSource()
	{
	}

	public static string pluginVersion()
	{
		return null;
	}

	public static string unityVersion()
	{
		return null;
	}

	public void onApplicationPause(bool pause)
	{
	}

	public void validateIntegration()
	{
	}

	public void shouldTrackNetworkState(bool track)
	{
	}

	public void setAdaptersDebug(bool enabled)
	{
	}

	public void setMetaData(string key, string value)
	{
	}

	public void setManualLoadRewardedVideo(bool isOn)
	{
	}

	public void setUserId(string userId)
	{
	}

	public void init(string appKey)
	{
	}

	public void init(string appKey, params string[] adUnits)
	{
	}

	[Obsolete]
	public void loadManualRewardedVideo()
	{
	}

	public void loadRewardedVideo()
	{
	}

	public void showRewardedVideo(string placementName)
	{
	}

	public bool isRewardedVideoAvailable()
	{
		return false;
	}

	public bool isRewardedVideoPlacementCapped(string placementName)
	{
		return false;
	}

	public void loadInterstitial()
	{
	}

	public void showInterstitial(string placementName)
	{
	}

	public bool isInterstitialReady()
	{
		return false;
	}

	public bool isInterstitialPlacementCapped(string placementName)
	{
		return false;
	}

	public void setSegment(IronSourceSegment segment)
	{
	}

	public void setConsent(bool consent)
	{
	}
}
