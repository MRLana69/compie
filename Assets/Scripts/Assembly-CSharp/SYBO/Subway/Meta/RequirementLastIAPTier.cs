using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementLastIAPTier : RequirementWithOperatorIntInstance
	{
		public RequirementLastIAPTier(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
