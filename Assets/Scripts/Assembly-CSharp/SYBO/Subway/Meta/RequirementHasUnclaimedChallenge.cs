using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasUnclaimedChallenge : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
