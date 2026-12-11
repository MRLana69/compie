using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementNoSocialConnection : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
