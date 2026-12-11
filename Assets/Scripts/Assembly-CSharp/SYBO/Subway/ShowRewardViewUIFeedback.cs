using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class ShowRewardViewUIFeedback : UIEnqueueFeedback
	{
		private List<RewardItemData> _rewards;

		private RewardViewSystem _viewSystem;

		public ShowRewardViewUIFeedback(List<RewardItemData> rewards)
		{
		}

		public override void Execute()
		{
		}

		protected override void Dismiss()
		{
		}
	}
}
