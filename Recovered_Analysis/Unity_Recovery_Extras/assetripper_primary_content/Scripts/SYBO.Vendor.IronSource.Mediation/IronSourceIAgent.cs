public interface IronSourceIAgent
{
	void onApplicationPause(bool pause);

	void validateIntegration();

	void shouldTrackNetworkState(bool track);

	void setAdaptersDebug(bool enabled);

	void setMetaData(string key, string value);

	void setManualLoadRewardedVideo(bool isOn);

	void setUserId(string userId);

	void init(string appKey);

	void init(string appKey, params string[] adUnits);

	void loadRewardedVideo();

	void showRewardedVideo(string placementName);

	bool isRewardedVideoAvailable();

	bool isRewardedVideoPlacementCapped(string placementName);

	void loadInterstitial();

	void showInterstitial(string placementName);

	bool isInterstitialReady();

	bool isInterstitialPlacementCapped(string placementName);

	void setSegment(IronSourceSegment segment);

	void setConsent(bool consent);
}
