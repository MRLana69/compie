using System;
using System.Threading;
using SYBO.Ads.Configuration;
using SYBO.Ads.Data;
using SYBO.Ads.Interstitial;
using SYBO.Ads.RewardedAd;
using SYBO.Ads.Services;
using SYBO.Ads.Utility;
using SYBO.Core.Logging;

namespace SYBO.Ads.Provider;

public abstract class BaseAdManagerProvider : IInstanceValidator
{
	protected static Action OnAnyAdPlayedAction;

	protected static Action OnAnyAdClosedAction;

	protected static Action OnAnyInterstitialOpened;

	protected static Action OnAnyInterstitialClosed;

	protected static Action<ImpressionData> OnImpressionDataSuccess;

	protected Action<long> OnRewardedVideoLoaded;

	protected readonly Log _logger;

	public AdUserData UserData { get; protected set; }

	public bool IsAnyRewardedAdPlaying { get; private set; }

	public event Action OnAnyAdOpened
	{
		add
		{
		}
		remove
		{
		}
	}

	public event Action OnAnyAdClosed
	{
		add
		{
		}
		remove
		{
		}
	}

	public event Action<ImpressionData> OnImpressionSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public event Action<long> OnRewardedAdLoaded
	{
		add
		{
		}
		remove
		{
		}
	}

	public BaseAdManagerProvider(Log logger)
	{
	}

	public abstract bool IsValidInstance();

	public abstract void Initialize(AdConfiguration configuration, AdUserData user, bool disableAutoAdLoading);

	protected abstract AdRequest CreateRewardedAdRequest(string placementName, Action<AdResponse> onResponse, CancellationTokenSource tokenSource, RequestType requestType = RequestType.Single);

	protected abstract AdRequest CreateInterstitialAdRequest(string placementName, Action<AdResponse> onResponse, CancellationTokenSource tokenSource, RequestType requestType = RequestType.Single);

	public abstract void SetupSegmentReceivedListener(Action<string> listener);

	public abstract void ForceUserDataSet(string dataSetName);

	public abstract bool IsRewardedAdCapped(string placementName);

	public abstract bool IsInterstitialCapped(string placementName);

	public abstract void SetUserConsent(bool consentGiven);

	public abstract AbstractRewardedAd CreateRewardedAd(string placementName, IRewardedAdListener listener);

	public abstract AbstractInterstitial CreateInterstitial(string placementName, IInterstitialListener listener);

	protected void OnRewardedAdClosed()
	{
	}

	protected void OnInterstitialClosed()
	{
	}

	internal bool Play(AbstractRewardedAd ad)
	{
		return false;
	}

	public void RequestRewardedAd(string placementName, Action<AdResponse> onResponse, CancellationTokenSource tokenSource, RequestType requestType = RequestType.Single)
	{
	}

	public void RequestInterstitial(string placement, CancellationTokenSource tokenSource, Action<AdResponse> onResponse, RequestType requestType = RequestType.Multiple)
	{
	}

	internal bool Play(AbstractInterstitial interstitial)
	{
		return false;
	}

	public virtual void ValidateIntegration()
	{
	}
}
