using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasNeverSeenTooltipId : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementHasNeverSeenTooltipId(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
