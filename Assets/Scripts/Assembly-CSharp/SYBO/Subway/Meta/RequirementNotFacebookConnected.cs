using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementNotFacebookConnected : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
