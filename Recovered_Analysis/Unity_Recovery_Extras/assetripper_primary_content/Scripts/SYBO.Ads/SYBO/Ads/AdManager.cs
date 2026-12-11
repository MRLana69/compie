using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Ads.Authorization;
using SYBO.Ads.Conditionals;
using SYBO.Ads.Configuration;
using SYBO.Ads.Data;
using SYBO.Ads.Interstitial;
using SYBO.Ads.Provider;
using SYBO.Ads.RewardedAd;
using SYBO.Ads.Services;
using SYBO.Ads.Utility;
using SYBO.Core.Logging;
using SYBO.Singletons;
using UnityEngine;

namespace SYBO.Ads;

[Serializable]
public class AdManager : Singleton<AdManager>
{
	private AdConfiguration _configuration;

	private BaseAdManagerProvider _provider;

	private AdvertisingIdHelper _advertisingIdHelper;

	private AdUserData _userData;

	protected List<AbstractInterstitial> _readyInterstitials;

	protected List<AbstractRewardedAd> _readyRewardedVideos;

	public bool IsInitialized { get; private set; }

	public Log Logger { get; set; }

	public bool IsRewardedAdPlaying => false;

	public bool IsAdPlaying { get; private set; }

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

	public event Action<ImpressionData> OnAdImpressionSuccess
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

	public bool HasInterstitialReady(string placementName)
	{
		return false;
	}

	public bool HasRewardedVideoReady(string placementName)
	{
		return false;
	}

	public override void Initialize()
	{
	}

	public override void InitializeForEditor()
	{
	}

	public void Initialize(Log logger, AdUserData user, bool disableAutoAdLoading = false)
	{
	}

	public static Task<ATTrackingManagerAuthorizationStatus> RequestATTrackingAuthorization(CancellationToken ct, bool force = false)
	{
		return null;
	}

	public (bool, bool) RequestAdvertisingIdentifierAsync(Application.AdvertisingIdentifierCallback delegateMethod)
	{
		return default;
	}

	public void ValidateIntegration()
	{
	}

	private bool IsPlacementClientCapped(ClientCappingConditionalList.AdUnit adUnit, string placementName)
	{
		return false;
	}

	public void SetUserConsent(bool consentGiven)
	{
	}

	public void RequestInterstitial(string placement, RequestType type, CancellationTokenSource tokenSource, Action<AdResponse> onResponse)
	{
	}

	public AbstractInterstitial CreateInterstitial(string placementName, IInterstitialListener listener)
	{
		return null;
	}

	public bool Play(AbstractInterstitial ad)
	{
		return false;
	}

	public bool PlayLoadedInterstitial(string placementName)
	{
		return false;
	}

	public bool IsInterstitialCapped(string placementName)
	{
		return false;
	}

	public void RequestRewardedAd(string placementName, RequestType type, CancellationTokenSource tokenSource, Action<AdResponse> onResponse)
	{
	}

	public AbstractRewardedAd CreateRewardedAd(string placementName, IRewardedAdListener listener)
	{
		return null;
	}

	public bool Play(AbstractRewardedAd ad)
	{
		return false;
	}

	public bool PlayLoadedRewardedVideo(string placementName)
	{
		return false;
	}

	public bool IsRewardedAdCapped(string placementName)
	{
		return false;
	}
}
