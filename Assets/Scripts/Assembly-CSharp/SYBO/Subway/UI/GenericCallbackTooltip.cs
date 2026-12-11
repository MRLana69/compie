using System;

namespace SYBO.Subway.UI
{
	public class GenericCallbackTooltip : SimpleTooltip<GenericCallbackTooltipData>
	{
		private Action _callback;

		protected override void OnInitialize(GenericCallbackTooltipData data)
		{
		}

		public override void OnTooltipClicked()
		{
		}

		public static GenericCallbackTooltipData CreateData(Action clickCallback)
		{
			return null;
		}
	}
}
