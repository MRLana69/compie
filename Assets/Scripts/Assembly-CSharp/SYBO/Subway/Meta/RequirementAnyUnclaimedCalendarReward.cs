using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementAnyUnclaimedCalendarReward : AbstractRequirementInstance
	{
		private string _rawValue;

		public override bool Validate()
		{
			return false;
		}
	}
}
