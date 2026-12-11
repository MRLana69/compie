using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementBaseMultiplier : RequirementWithOperatorIntInstance
	{
		public RequirementBaseMultiplier(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
