using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class RewardIDValidator : JsonPropertyValidationAttribute
	{
		public override void AddConstraint(JsonSchema objectSchema, JsonFieldInfo fieldInfo)
		{
		}

		private JsonSchema GetCurrencyRewardSchema()
		{
			return null;
		}

		private JsonSchema GetLootboxRewardSchema()
		{
			return null;
		}

		private JsonSchema GetCharacterRewardSchema()
		{
			return null;
		}

		private JsonSchema GetHoverboardRewardSchema()
		{
			return null;
		}

		private JsonSchema GetCityRewardSchema()
		{
			return null;
		}

		private JsonSchema GetIdRewardSchema(RewardType rewardType, Type referenceType)
		{
			return null;
		}

		private JsonSchema GetOtherRewardsSchema()
		{
			return null;
		}
	}
}
