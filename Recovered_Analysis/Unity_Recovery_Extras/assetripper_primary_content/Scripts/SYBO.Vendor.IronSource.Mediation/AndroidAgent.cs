using UnityEngine;

public class AndroidAgent : IronSourceIAgent
{
	private static AndroidJavaObject _androidBridge;

	private static readonly string AndroidBridge;

	public AndroidJavaObject getBridge()
	{
		return null;
	}

	private void initEventsDispatcher()
	{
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
