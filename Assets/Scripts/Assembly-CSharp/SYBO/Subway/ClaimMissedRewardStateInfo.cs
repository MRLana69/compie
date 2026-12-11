using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Calendar;

namespace SYBO.Subway
{
	public class ClaimMissedRewardStateInfo : StateInfo
	{
		public List<Currency> SkipPrices { get; set; }

		public List<RewardItemData> Rewards { get; set; }

		public int Index { get; set; }

		public CalendarInstanceData CalendarInstanceData { get; set; }
	}
}
