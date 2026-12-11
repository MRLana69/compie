using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementIsInTimeslot : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementIsInTimeslot(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
