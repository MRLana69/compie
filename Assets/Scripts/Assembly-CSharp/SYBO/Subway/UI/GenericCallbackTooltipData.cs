using System;

namespace SYBO.Subway.UI
{
	public class GenericCallbackTooltipData : TooltipData
	{
		public Action Callback;

		public GenericCallbackTooltipData(Action callback)
		{
		}
	}
}
