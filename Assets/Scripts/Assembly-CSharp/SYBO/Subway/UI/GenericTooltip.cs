using UnityEngine;

namespace SYBO.Subway.UI
{
	public class GenericTooltip : GenericBaseTooltip<GenericTooltipData>
	{
		[SerializeField]
		private TooltipArrowAnchor _testAnchor;

		public void DebugAnchorPos()
		{
		}

		public static GenericTooltipData CreateData(ITooltipLocale locale, TooltipArrowAnchor anchor = TooltipArrowAnchor.BottomCenter)
		{
			return null;
		}
	}
}
