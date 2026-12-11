using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class ProductCostValidator : JsonPropertyValidationAttribute
	{
		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}

		private JsonSchema GetNonConsumableIAPSchema()
		{
			return null;
		}

		private JsonSchema GetConsumableIAPSchema()
		{
			return null;
		}
	}
}
