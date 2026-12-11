using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementIsCity : RequirementStringArrayInstance
	{
		public const string DefaultCity = "default";

		public RequirementIsCity(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
