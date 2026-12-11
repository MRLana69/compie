using System;
using SYBO.Ads.Utility;
using SYBO.Core.Logging;

namespace SYBO.Ads.Interstitial;

public class EditorInterstitial : AbstractInterstitial
{
	private readonly EditorAd _ad;

	private readonly Action _onShown;

	private readonly Action _onClose;

	public EditorInterstitial(Log logger, IInterstitialListener listener, string placementName, float duration, float closeDelay, float failureRate, int adCanvasSortOrder, Action OnAdShown, Action OnAdClosed)
		: base(null, null, null)
	{
	}

	protected override void Dispose()
	{
	}

	protected override void PresentAd()
	{
	}

	private void OnEditorAdShown()
	{
	}

	private void OnEditorAdClosed()
	{
	}
}
