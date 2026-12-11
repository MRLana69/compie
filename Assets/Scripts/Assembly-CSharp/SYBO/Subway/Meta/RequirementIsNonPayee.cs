using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementIsNonPayee : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
