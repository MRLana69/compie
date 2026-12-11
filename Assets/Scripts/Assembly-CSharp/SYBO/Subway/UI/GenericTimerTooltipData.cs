using System;

namespace SYBO.Subway.UI
{
	public class GenericTimerTooltipData : GenericTooltipData
	{
		public bool ShowTimer;

		public TimeSpan TimeSpan;

		public GenericTimerTooltipData(ITooltipLocale locale)
			: base(null)
		{
		}
	}
}
