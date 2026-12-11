using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	public class ArrayMinItemsAttribute : JsonPropertyValidationAttribute
	{
		private int _minItems;

		public ArrayMinItemsAttribute(int minItems)
		{
		}

		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}
	}
}
