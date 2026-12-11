using System;
using System.Threading;
using SYBO.Ads.Services;
using SYBO.Subway;

public class NullContinuationAd : IContinuationAd
{
	private Action _onSuccess;

	public NullContinuationAd(Action OnWatchedAdSuccess)
	{
	}

	public void Play(string placement)
	{
	}

	public void RequestAd(InterstitialLocation placement, RequestType type, CancellationTokenSource tokenSource)
	{
	}
}
