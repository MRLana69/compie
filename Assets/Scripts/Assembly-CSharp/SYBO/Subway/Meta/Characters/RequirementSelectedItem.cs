using System;
using System.Collections.Generic;
using SYBO.Components.Json;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Characters
{
	public abstract class RequirementSelectedItem : RequirementStringArrayInstance
	{
		private const string MetaDataItems = "items";

		private const string MetaItemFieldId = "id";

		private const string MetaItemFieldLimitRuns = "limitRuns";

		private const string MetaItemFieldTryable = "tryable";

		private const string MetaItemFieldCooldown = "cooldown";

		private const string MetaItemFieldSkipCostKeys = "skipCostKeys";

		private const string MetaItemFieldAlternativeSkipCost = "alternativeSkipCost";

		public JsonDict Meta;

		[NonSerialized]
		private List<ChallengeRequirementMetaItem> _metaItems;

		protected RequirementSelectedItem(string rawValue, RequirementOperation operation, JsonDict meta)
			: base(null, RequirementOperation.Equal)
		{
		}

		private void ParseMeta()
		{
		}

		private ChallengeRequirementMetaItem GetMetaItem(string itemID)
		{
			return null;
		}

		public int GetItemCooldown(string itemId)
		{
			return 0;
		}

		public int GetRequiredItemIndex(string itemId)
		{
			return 0;
		}

		public bool IsTryable(string itemId)
		{
			return false;
		}

		public List<int> GetItemSkipCost(string itemId)
		{
			return null;
		}

		public Currency GetItemAlternativeSkipCost(string itemId)
		{
			return null;
		}
	}
}
