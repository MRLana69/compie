using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class ArrayMaxItemsAttribute : JsonPropertyValidationAttribute
	{
		private int _maxItems;

		public ArrayMaxItemsAttribute(int maxItems)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
