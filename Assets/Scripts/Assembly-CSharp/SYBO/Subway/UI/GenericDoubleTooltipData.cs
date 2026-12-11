namespace SYBO.Subway.UI
{
	public class GenericDoubleTooltipData : GenericTooltipData
	{
		private ITooltipLocale SubLocalizedText;

		public GenericDoubleTooltipData(ITooltipLocale locale, ITooltipLocale subText)
			: base(null)
		{
		}

		public string GetLocalizedSubText()
		{
			return null;
		}
	}
}
