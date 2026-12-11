using SYBO.Components.Json;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Characters
{
	public class RequirementSelectedCharacter : RequirementSelectedItem
	{
		public RequirementSelectedCharacter(string rawValue, RequirementOperation operation, JsonDict meta)
			: base(null, RequirementOperation.Equal, null)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
