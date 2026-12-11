using System.Threading;
using SYBO.Ads.Services;
using SYBO.Subway;

public interface IContinuationAd
{
	void RequestAd(InterstitialLocation placement, RequestType type, CancellationTokenSource tokenSource);

	void Play(string placement);
}
