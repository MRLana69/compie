using System;

namespace SYBO.Subway.Meta.Merger
{
	public class UISeenModelMerger : ModelMerger<UISeenModel>
	{
		public override void MergeInner(UISeenModel source, UISeenModel other, MergeGameSnapshot gameSnapshot)
		{
		}

		private DateTime GetDateTimeToKeep(DateTime a, DateTime b)
		{
			return default;
		}

		private PromotionSeenInfo GetPromotionInfoToKeep(PromotionSeenInfo a, PromotionSeenInfo b)
		{
			return null;
		}

		private PopupSeenInfo GetPopupInfoToKeep(PopupSeenInfo a, PopupSeenInfo b)
		{
			return null;
		}
	}
}
