using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class DictionaryMaxItemsAttribute : JsonPropertyValidationAttribute
	{
		private int _maxItems;

		public DictionaryMaxItemsAttribute(int maxItems)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
