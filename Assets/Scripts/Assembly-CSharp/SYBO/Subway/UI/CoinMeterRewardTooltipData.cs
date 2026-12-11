using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.UI
{
	public class CoinMeterRewardTooltipData : TooltipData
	{
		private ITooltipLocale LocalizedText;

		public List<RewardWithFallback> Rewards;

		public CoinMeterRewardTooltipData(ITooltipLocale locale, List<RewardWithFallback> rewards)
		{
		}

		public string GetLocalizedText()
		{
			return null;
		}
	}
}
