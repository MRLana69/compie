using SYBO.Ads.Conditionals;

namespace SYBO.Subway
{
	public class RegionalComplianceConditional : ClientCappingConditional
	{
		private const int DailyCapGermany = 8;

		public override bool IsPlacementCapped()
		{
			return false;
		}
	}
}
