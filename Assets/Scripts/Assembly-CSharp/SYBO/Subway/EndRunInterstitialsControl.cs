namespace SYBO.Subway
{
	public class EndRunInterstitialsControl : InterstitialsControl
	{
		private bool _requestedReRun;

		public void SetRequestedReRun(bool requestedReRun)
		{
		}

		protected override InterstitialLocation GetInterstitialLocation()
		{
			return InterstitialLocation.AppOpen;
		}
	}
}
