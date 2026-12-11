namespace SYBO.Ads.Interstitial;

public interface IInterstitialListener
{
	void OnInterstitialClosed(InterstitialStatus status);

	void OnInterstitialWatchFailure();
}
