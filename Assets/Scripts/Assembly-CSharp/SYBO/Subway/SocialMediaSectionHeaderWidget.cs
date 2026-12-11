using System;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class SocialMediaSectionHeaderWidget : SectionHeaderWidget
	{
		private const string HeadlineAllRewardsClaimed = "ui.store.socialMediaRewardsHeadline2";

		private string LocalizedReplacementHeadline => null;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void UpdateHeader()
		{
		}

		private void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
