using System;
using System.Diagnostics;
using System.Threading;
using SYBO.Ads.Data;
using SYBO.Ads.Interstitial;
using SYBO.Ads.Mediation.Ironsource.Configuration;
using SYBO.Ads.Provider;
using SYBO.Ads.RewardedAd;
using SYBO.Ads.Services;
using SYBO.Core.Logging;

namespace SYBO.Ads.Mediation.Ironsource.Provider;

public class IronSourceAdManagerProvider : AdManagerProvider<IronSourceAdConfiguration>
{
	private const string AdMobKeyChildDirectedTreatment = "AdMob_TFCD";

	private const string AdMobKeyUnderAgeOfConsent = "AdMob_TFUA";

	private const string AppLovingKeyUnderAgeRestricted = "AppLovin_AgeRestrictedUser";

	private const string IronSourceKeyChildFlag = "is_child_directed";

	private const string IronSourceKeyRestrictDeviceIdFlag = "IS_DeviceID_OptOut";

	private const string FacebookCacheFlagKey = "Facebook_IS_CacheFlag";

	private const string AddColonyCOPPAFlagKey = "AdColony_COPPA";

	private const string AddColonyRestrictDeviceIdFlag = "AdColony_APP_Child_Directed";

	private const string UnityAdsCOPPAFlagKey = "UnityAds_coppa";

	private const string GameloftMetaDeviceModel = "g_device_model";

	private const string GameloftMetaIDFV = "g_idfv";

	private const string AdImpressionRewardedVideoAdUnit = "rewarded_video";

	private Stopwatch _rewardedVideoAdOpenedTimer;

	private Stopwatch _interstitialAdOpenedTimer;

	private object _lockObj;

	private Stopwatch _adLoadTimer;

	private object _adLoadTimerLock;

	private bool _manualAdLoadEnabled;

	public IronSourceAdManagerProvider(Log logger)
		: base((Log)null)
	{
	}

	protected override void InitializeInternal(AdUserData adUserData, bool disableAutoAdLoading)
	{
	}

	public override void SetupSegmentReceivedListener(Action<string> listener)
	{
	}

	protected override AdRequest CreateRewardedAdRequest(string placementName, Action<AdResponse> onResponse, CancellationTokenSource tokenSource, RequestType requestType = RequestType.Single)
	{
		return null;
	}

	public override AbstractRewardedAd CreateRewardedAd(string placementName, IRewardedAdListener listener)
	{
		return null;
	}

	public override AbstractInterstitial CreateInterstitial(string placementName, IInterstitialListener listener)
	{
		return null;
	}

	protected override AdRequest CreateInterstitialAdRequest(string placementName, Action<AdResponse> onResponse, CancellationTokenSource tokenSource, RequestType requestType = RequestType.Multiple)
	{
		return null;
	}

	public override bool IsRewardedAdCapped(string placementName)
	{
		return false;
	}

	public override bool IsInterstitialCapped(string placementName)
	{
		return false;
	}

	public override void SetUserConsent(bool consentGiven)
	{
	}

	public override void ValidateIntegration()
	{
	}

	public override bool IsValidInstance()
	{
		return false;
	}

	private void SetupAdImpressionCallbacks()
	{
	}

	private void SYBO_OnAdPlayRequested(bool isInterstitial)
	{
	}

	private void SYBO_OnAdClosed(bool isInterstitial)
	{
	}

	private void ImpressionDataReadyEvent(IronSourceImpressionData obj)
	{
	}

	private void SetupRewardedAdLoadTimeTrackers()
	{
	}

	private void OnRewardedVideoAdManualLoadTriggered()
	{
	}

	private void IronSource_OnRewardedVideoAvailabilityChanged(bool obj)
	{
	}
}
