using System;
using SYBO.Ads.Interstitial;

namespace SYBO.Subway
{
	public class BaseInterstitialAd : IInterstitialListener
	{
		private Action _onDone;

		public BaseInterstitialAd(Action onAdDone)
		{
		}

		public void SetCallback(Action onAdDone)
		{
		}

		public bool IsReady(string placementId)
		{
			return false;
		}

		public virtual bool TryPlayInterstitial(string placementId)
		{
			return false;
		}

		public void OnInterstitialClosed(InterstitialStatus status)
		{
		}

		public void OnInterstitialWatchFailure()
		{
		}

		private void NotifyDone()
		{
		}
	}
}
