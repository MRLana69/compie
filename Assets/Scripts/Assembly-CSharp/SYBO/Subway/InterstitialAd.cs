using SYBO.Subway.Analytics;

namespace SYBO.Subway
{
	public class InterstitialAd : BaseInterstitialAd
	{
		private InterstitialAdServedEvent _interstitialAdServedEvent;

		public InterstitialAd()
			: base(null)
		{
		}

		public bool TryShowInterstitial(string placementId)
		{
			return false;
		}
	}
}
