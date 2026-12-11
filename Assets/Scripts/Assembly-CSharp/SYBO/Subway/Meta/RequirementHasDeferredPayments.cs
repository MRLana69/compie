using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasDeferredPayments : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
