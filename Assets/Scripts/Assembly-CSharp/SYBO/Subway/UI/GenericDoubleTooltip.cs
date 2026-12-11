using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class GenericDoubleTooltip : GenericBaseTooltip<GenericDoubleTooltipData>
	{
		[SerializeField]
		private TextMeshProLocalized _subLocalized;

		protected override void OnInitialize(GenericDoubleTooltipData data)
		{
		}

		public static GenericDoubleTooltipData CreateData(ITooltipLocale locale, ITooltipLocale subText, TooltipArrowAnchor anchor = TooltipArrowAnchor.BottomCenter)
		{
			return null;
		}
	}
}
