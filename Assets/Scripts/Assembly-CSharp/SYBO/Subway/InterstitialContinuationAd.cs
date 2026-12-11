using System;
using System.Threading;
using SYBO.Ads.Services;

namespace SYBO.Subway
{
	public class InterstitialContinuationAd : BaseInterstitialAd, IContinuationAd
	{
		public InterstitialContinuationAd(Action OnWatchedAdSuccess)
			: base(null)
		{
		}

		public void RequestAd(InterstitialLocation placement, RequestType type, CancellationTokenSource tokenSource)
		{
		}

		public void Play(string placement)
		{
		}
	}
}
