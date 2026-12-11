using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	public class ChallengesModelRequirementsMetaPatch : ModelPatcher<ChallengeModel>
	{
		private const string IdField = "id";

		private const string IndexField = "index";

		private const string LimitRunsField = "limitRuns";

		private const string TryableField = "tryable";

		private const string CooldownField = "cooldown";

		private const string SkipCostField = "skipCost";

		private const string SkipCostKeysField = "skipCostKeys";

		private const string AlternativeSkipCostField = "alternativeSkipCost";

		private const string ItemsField = "items";

		protected override void ApplyPatchesInner(ChallengeModel model)
		{
		}

		private bool TryPatchParticipationRequirements(RequirementsCollection requirements)
		{
			return false;
		}
	}
}
