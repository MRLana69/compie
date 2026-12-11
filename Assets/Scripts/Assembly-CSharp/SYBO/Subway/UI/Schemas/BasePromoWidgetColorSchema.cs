using System;

namespace SYBO.Subway.UI.Schemas
{
	[Serializable]
	public class BasePromoWidgetColorSchema : UIColorSchema
	{
		public LabelFontData Headline;

		public LabelFontData Description;

		public StripedBackgroundColorData[] BackgroundColorsData;
	}
}
