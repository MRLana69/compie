using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class FreeCoinsAdWatchingControl : RewardedAdWatchingControl
	{
		public override AdPlacementOptionsId GetAdPlacementOptionsId()
		{
			return null;
		}

		protected override void WatchAdButton_OnWatchedAdSuccess()
		{
		}
	}
}
