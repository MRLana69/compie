using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasNotTravelled : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
