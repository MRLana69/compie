using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementNoFacebookGift : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
