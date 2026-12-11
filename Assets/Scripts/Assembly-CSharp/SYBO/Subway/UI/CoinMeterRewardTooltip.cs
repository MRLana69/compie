using System.Collections.Generic;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class CoinMeterRewardTooltip : SimpleTooltip<CoinMeterRewardTooltipData>
	{
		[SerializeField]
		private ModularRewardWidget[] _rewardWidgets;

		[SerializeField]
		private TextMeshProLocalized _localized;

		protected override void OnInitialize(CoinMeterRewardTooltipData data)
		{
		}

		private void RefreshRewards(List<RewardWithFallback> rewards)
		{
		}

		public static CoinMeterRewardTooltipData CreateData(ITooltipLocale locale, List<RewardWithFallback> rewards)
		{
			return null;
		}
	}
}
