namespace SYBO.Subway.UI
{
	public class GenericTooltipData : TooltipData
	{
		private ITooltipLocale LocalizedText;

		public TooltipArrowAnchor Anchor;

		public TooltipLocation Location;

		public GenericTooltipData(ITooltipLocale locale)
		{
		}

		public string GetLocalizedText()
		{
			return null;
		}
	}
}
