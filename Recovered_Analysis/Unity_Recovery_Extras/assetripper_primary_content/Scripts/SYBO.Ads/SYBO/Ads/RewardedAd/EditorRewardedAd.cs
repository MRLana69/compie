using System;
using SYBO.Ads.Configuration;
using SYBO.Ads.Utility;
using SYBO.Core.Logging;

namespace SYBO.Ads.RewardedAd;

public class EditorRewardedAd : AbstractRewardedAd
{
	private readonly EditorAd _ad;

	private readonly Action _onClose;

	private readonly Action _onShown;

	public EditorRewardedAd(Log logger, IRewardedAdListener listener, string placementName, float duration, float openDelay, float closeDelay, float failureRate, EditorAdConfiguration.WatchFailureType failureType, int adCanvasSortOrder, Action OnAdShown, Action OnAdClosed)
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

	private void OnEditorAdSuccess()
	{
	}
}
