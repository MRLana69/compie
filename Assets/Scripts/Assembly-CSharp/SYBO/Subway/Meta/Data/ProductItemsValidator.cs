using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class ProductItemsValidator : JsonPropertyValidationAttribute
	{
		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}

		private JsonSchema GetItemCountValidationSchema()
		{
			return null;
		}

		private JsonSchema GetProductItemTypeSchema(ProductType productType, RewardType rewardType)
		{
			return null;
		}
	}
}
