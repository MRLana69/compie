using System;
using System.Collections.Generic;
using Kiloo.Common.Ads;

public class AdEventLogger : IAdEventListener
{
	private struct CacheAttemptInfo
	{
		public AdType adType;

		public string providerID;

		public string providerTier;

		public DateTime startCacheTime;

		public TimeSpan timePaused;
	}

	private const string EVENT_INTERSTITIAL_PROVIDER_REQUEST = "AdSystem2.0_Interstitial Providers Request";

	private const string EVENT_INTERSTITIAL_PROVIDER_SHOW = "AdSystem2.0_Interstitial Providers Show";

	private const string EVENT_INTERSTITIAL_SHOW_DAILY_LIMIT_REACHED = "AdSystem2.0_Interstitials Show Daily Limit Reached";

	private const string EVENT_INTERSTITIAL_SHOW_HOURLY_LIMIT_REACHED = "AdSystem2.0_Interstitials Show Hourly Limit Reached";

	private const string EVENT_INTERSTITIAL_SHOW_NEW_USER_LIMIT_REACHED = "AdSystem2.0_Interstitials Show New User Limit Reached";

	private const string EVENT_INTERSTITIAL_SHOW_TIME_BETWEEN_ADS_LIMIT_REACHED = "AdSystem2.0_Interstitials Show Time Between Ads Limit Reached";

	private const string EVENT_VIDEOADS_CACHE_REQUEST_ENDED = "AdSystem2.0_VideoAds Cache Request Ended";

	private const string EVENT_VIDEOADS_PROVIDER_SHOW = "AdSystem2.0_VideoAds Providers Show";

	private const string EVENT_VIDEOADS_FAILED_TO_SHOW = "AdSystem2.0_Failed To Show Video Provider";

	private const string EVENT_ADS_CACHING_TIME = "AdSystem2.0_Ads Caching Time";

	private const string EVENT_FAILED_TO_INITIALIZE_PROVIDER = "AdSystem2.0_Failed To Initialize Provider";

	private const string EVENT_END_OF_WATERFALL = "AdSystem2.0_End of waterfall";

	private const string EVENT_ARGVALUE_INTERSTITIAL_REQUEST_SUCCESS = "Request Success";

	private const string EVENT_ARGVALUE_INTERSTITIAL_REQUEST_FAILED = "Request Failed";

	private const string EVENT_ARGVALUE_INTERSTITIAL_REQUEST_TIMEOUT = "Request TimeOut";

	private const string EVENT_ARGVALUE_INTERSTITIAL_REQUEST_FAILED_TO_SHOW = "Request Failed To Show";

	private const string EVENT_ARGVALUE_INTERSTITIAL_SHOW_AD = "Show Ad";

	private const string EVENT_ARGVALUE_INTERSTITIAL_CLICK = "Click";

	private const string EVENT_ARGVALUE_INTERSTITIAL_DISMISSED = "Dismissed Ad";

	private const string EVENT_ARGKEY_INTERSTITIAL_LIMIT = "Limit";

	private const string EVENT_ARGVALUE_VIDEO_REQUEST_SUCCESS = "Success";

	private const string EVENT_ARGVALUE_VIDEO_REQUEST_FAILED = "Failed";

	private const string EVENT_ARGVALUE_VIDEO_REQUEST_TIMEDOUT = "Timedout";

	private const string EVENT_ARGVALUE_VIDEO_SHOW_START = "Video starts";

	private const string EVENT_ARGVALUE_VIDEO_SHOW_COMPLETE = "Video completes";

	private const string EVENT_ARGVALUE_VIDEO_SHOW_CLICKED = "Video clicked";

	private const string EVENT_ARGVALUE_VIDEO_SHOW_FAILED = "Video failed to show";

	private const string EVENT_ARGKEY_PROVIDER_RESULT = "{0}_{1} Result";

	private const string EVENT_ARGKEY_PROVIDER_FAILED = "{0} Fails";

	private const string EVENT_ARGVALUE_PROVIDER = "Provider";

	private const string EVENT_ARGKEY_CACHE_TIME = "{0}{1}{2} Time";

	private const string EVENT_ARGVALUE_WATERFALL_INTEGER = "Integer";

	private const string EVENT_ARGKEY_WATERFALL_COUNT = "{0}_{1}";

	private const int WATERFALL_COUNT_LIMIT = 20;

	private readonly string EVENT_ARGKEY_WATERFALL_ABOVE_LIMIT;

	private Dictionary<string, int> _priorityListIterationCounter;

	private Dictionary<AdCacheSlotInfo, CacheAttemptInfo> _cacheInfo;

	private DateTime _onPauseTime;

	public void WillShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public void ShowedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public void CachedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
	{
	}

	public void DismissedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public void StartedCachingAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	private void OnApplicationPaused()
	{
	}

	private void OnApplicationResumed()
	{
	}

	public void FinishedWatchingVideo(string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public void FailedToCacheAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	private void LogCacheTime(AdType adType, string providerTier, AdCacheSlotInfo adCacheSlotInfo, string status)
	{
	}

	public void FailedToShowAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public void FailedToInitAdProvider(string providerID)
	{
	}

	public void CachingTimedOut(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	public void ClickedAd(AdType adType, string providerID, string providerTier, AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	public void ReachedDailyInterstitialLimit(int limit)
	{
	}

	public void ReachedHourlyInterstitialLimit(int limit)
	{
	}

	public void ReachedNewUserInterstitialLimit(int limit)
	{
	}

	public void ReachedTimeBetweenAdsInterstitialLimit(int limit)
	{
	}

	public void ChangedProvider(AdType adType, AdProviderInfo newProviderInfo, string changedWaterfallID)
	{
	}

	public void PriorityListWrapped(string waterfallID)
	{
	}

	private void LogProviderResult(string providerTier, AdCacheSlotInfo adCacheSlotInfo, string eventName, string eventValue)
	{
	}

	private void LogProviderResult(string providerTier, AdLocationInfo adLocationInfo, string eventName, string eventValue)
	{
	}
}
