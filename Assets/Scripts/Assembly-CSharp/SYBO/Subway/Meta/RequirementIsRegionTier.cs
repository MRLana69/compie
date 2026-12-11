using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementIsRegionTier : RequirementWithOperatorIntInstance
	{
		public RequirementIsRegionTier(string rawValue)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
