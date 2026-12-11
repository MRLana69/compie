using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class DailyKeysAdWatchingControl : RewardedAdWatchingControl
	{
		public TextMeshProLocalized SubHeadlineText;

		public override AdPlacementOptionsId GetAdPlacementOptionsId()
		{
			return null;
		}

		protected override void UpdateVisuals()
		{
		}

		private string TextGetter()
		{
			return null;
		}

		protected override void WatchAdButton_OnWatchedAdSuccess()
		{
		}
	}
}
