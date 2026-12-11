using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasInternet : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
