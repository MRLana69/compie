using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class HexColorStringAttribute : JsonPropertyValidationAttribute
	{
		private const string HexPattern = "^#([0-9a-fA-F]{6})$";

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
