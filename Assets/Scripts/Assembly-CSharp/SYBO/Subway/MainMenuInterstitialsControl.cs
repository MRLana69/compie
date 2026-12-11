namespace SYBO.Subway
{
	public class MainMenuInterstitialsControl : InterstitialsControl
	{
		private string _previousView;

		public void AssignStateInfo(string previousView)
		{
		}

		protected override InterstitialLocation GetInterstitialLocation()
		{
			return InterstitialLocation.AppOpen;
		}
	}
}
