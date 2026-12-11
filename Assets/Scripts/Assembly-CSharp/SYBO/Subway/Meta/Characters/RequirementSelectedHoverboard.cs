using SYBO.Components.Json;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Characters
{
	public class RequirementSelectedHoverboard : RequirementSelectedItem
	{
		public RequirementSelectedHoverboard(string rawValue, RequirementOperation operation, JsonDict meta)
			: base(null, RequirementOperation.Equal, null)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
