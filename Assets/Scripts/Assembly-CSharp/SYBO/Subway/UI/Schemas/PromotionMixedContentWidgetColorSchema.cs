using System;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class PromotionMixedContentWidgetColorSchema : PromotionWidgetColorSchema
	{
		public ThumbnailColorData ThumbnailColorData;

		public RewardLayoutColorData[] RewardLayoutData;
	}
}
