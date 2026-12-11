namespace SYBO.Subway.Analytics
{
	public abstract class SharedFeatureBaseEvent : AnalyticsDataEvent
	{
		protected const string NameUnlocked = "feature_rw_unlock";

		protected const string NameClaimed = "feature_rw_claim";

		protected const string FeatureOptIn = "feature_optin";

		private const string FeatureId = "feature_id";

		private const string FeatureSubId = "feature_sub_id";

		private const string RequirementType = "req_type";

		private const string RequirementValue = "req_val";

		private const string RequirementReachValue = "req_reach_val";

		private const string ScoreMultiplier = "score_multiplier";

		private const string ClaimType = "claim_type";

		private const string Location = "location";

		private const string TierNo = "tier_no";

		private const string Tiers = "tiers";

		private const string RequirementCondition = "req_condition";

		private const string UnlockType = "unlock_type";

		protected SharedFeatureBaseEvent(string name)
			: base(null)
		{
		}

		public SharedFeatureBaseEvent WithDefaultParameters(string featureId, string subFeatureId, string location)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithRequirements(SharedFeatureRequirementType requirementType, int reachedValue, int requirementValue)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithRequirements(SharedFeatureRequirementType requirementType, long reachedValue, int requirementValue)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithRequirements(SharedFeatureRequirementType requirementType, int reachedValue, int requirementValue, string requirementCondition)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithRequirements(string requirementType, int reachedValue, int requirementValue, string requirementCondition)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithRunInfo(int runNumber)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithClaimInfo(SharedFeatureClaimType claimType, int tiers, int tier, SharedFeaturePlacementType placement)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithUnlockInfo(string unlockType, int tiers, int tier, SharedFeaturePlacementType placement)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithUnlockInfo(int tiers, int tier, SharedFeaturePlacementType placement)
		{
			return null;
		}

		public SharedFeatureBaseEvent WithUnlockInfo(string unlockType, int tiers, int tier)
		{
			return null;
		}

		protected SharedFeatureBaseEvent WithOptinInfo(string featureId, string subFeatureId, string location, int tiers)
		{
			return null;
		}
	}
}
