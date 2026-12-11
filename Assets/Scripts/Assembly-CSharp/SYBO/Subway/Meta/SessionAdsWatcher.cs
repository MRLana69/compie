using SYBO.Ads.Data;

namespace SYBO.Subway.Meta
{
	public class SessionAdsWatcher
	{
		public SessionData Data;

		public void StartSession()
		{
		}

		public void Clean()
		{
		}

		private void OnRewardedAdLoaded(long time)
		{
		}

		private void OnAdImpression(ImpressionData impressionData)
		{
		}

		private void OnInterstitialRequested(string placement)
		{
		}

		private void OnRewardedAdVisualized(string placement)
		{
		}

		private void OnRewardedAdRequested(string placement)
		{
		}

		public void SessionEnd()
		{
		}

		public void Destroy()
		{
		}
	}
}
