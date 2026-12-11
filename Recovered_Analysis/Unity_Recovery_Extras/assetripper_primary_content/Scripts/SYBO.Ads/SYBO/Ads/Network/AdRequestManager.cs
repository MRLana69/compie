using System;
using System.Runtime.CompilerServices;
using SYBO.Ads.Services;
using SYBO.Core.Logging;
using SYBO.Singletons;

namespace SYBO.Ads.Network;

public class AdRequestManager : SingletonMonoBehaviour<AdRequestManager>
{
	private bool _initialized;

	private BaseAdService _interstitialAdService;

	private Log _logger;

	private BaseAdService _rewardAdservice;

	[CompilerGenerated]
	private Action<bool> m_OnApplicationPauseEvent;

	public AdDispatcher Dispatcher { get; private set; }

	public event Action<bool> OnApplicationPauseEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	public override void Initialize()
	{
	}

	public override void InitializeForEditor()
	{
	}

	public void Init(Log logger)
	{
	}

	public void EnqueueRewardedAd(AdRequest req)
	{
	}

	public void EnqueueInterstitial(AdRequest req)
	{
	}
}
