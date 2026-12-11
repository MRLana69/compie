using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class RequiredAttribute : JsonPropertyValidationAttribute
	{
		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
