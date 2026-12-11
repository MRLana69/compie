using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class RewardDetailsStateInfo : StateInfo
	{
		public RewardItemData Reward { get; set; }

		public int? Multiplier { get; set; }
	}
}
