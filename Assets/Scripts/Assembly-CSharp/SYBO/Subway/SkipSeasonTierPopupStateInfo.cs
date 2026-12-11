using SYBO.Components.UI;
using SYBO.Subway.Meta;

namespace SYBO.Subway
{
	public class SkipSeasonTierPopupStateInfo : StateInfo
	{
		public Currency SkipPrice { get; set; }

		public ISeasonHuntManager SeasonHuntManager { get; set; }
	}
}
