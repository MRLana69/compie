using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHoursSinceLastIAP : RequirementWithOperatorDoubleInstance
	{
		public RequirementHoursSinceLastIAP(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
