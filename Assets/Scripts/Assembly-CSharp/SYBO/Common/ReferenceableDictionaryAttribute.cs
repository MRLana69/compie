using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Common
{
	public class ReferenceableDictionaryAttribute : JsonPropertyValidationAttribute
	{
		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
