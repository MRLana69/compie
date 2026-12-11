using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class DictionaryMinItemsAttribute : JsonPropertyValidationAttribute
	{
		private int _minItems;

		public DictionaryMinItemsAttribute(int minItems)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
