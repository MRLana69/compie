using System;
using SYBO.Ads.Interstitial;
using SYBO.Core.Logging;

namespace SYBO.Ads.Mediation.Ironsource.Interstitial;

public class IronSourceInterstitial : AbstractInterstitial
{
	private readonly Action _onClose;

	public IronSourceInterstitial(Log logger, string placementName, IInterstitialListener listener, Action onAdClosed)
		: base(null, null, null)
	{
	}

	protected override void PresentAd()
	{
	}

	private void OnInterstitialFailedEvent(IronSourceError error)
	{
	}

	private void OnInterstitialClosedEvent()
	{
	}

	protected override void Dispose()
	{
	}
}
