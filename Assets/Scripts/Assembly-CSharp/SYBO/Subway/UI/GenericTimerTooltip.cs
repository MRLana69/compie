using System;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class GenericTimerTooltip : GenericBaseTooltip<GenericTimerTooltipData>
	{
		[SerializeField]
		private UITimeIndicator _timeIndicator;

		protected override void OnInitialize(GenericTimerTooltipData data)
		{
		}

		public static GenericTimerTooltipData CreateData(ITooltipLocale locale, bool showTime, TimeSpan span, TooltipArrowAnchor anchor = TooltipArrowAnchor.BottomCenter)
		{
			return null;
		}
	}
}
