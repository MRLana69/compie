using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasNewChallengeType : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementHasNewChallengeType(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
