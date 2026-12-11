namespace SYBO.Subway.Analytics
{
	public class ReviveOfferedEvent : AnalyticsDataEvent
	{
		private const string Revived = "revived";

		private const string ReviveChoice = "revive_choice";

		private const string RevivalBonus = "revival_bonus";

		private const string KeyReviveOffered = "key_revive_offered";

		private const string AdReviveOffered = "ad_revive_offered";

		private const string BonusReviveOffered = "bonus_revive_offered";

		private const string ReviveCommunicationOffered = "communication_offered";

		private const string ReviveCommunicationType = "communication_type";

		private const string ReviveCommunicationValue = "communication_value";

		private const string BonusNumber = "bonus_number";

		private const string BonusItemCount = "bonus_item_count";

		private const string BundleId = "bundle_id";

		public ReviveOfferedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(ReviveChoiceInfo choiceInfo, int currentGameNumber, int runNumber, bool hasReviveHint, string reviveHintType, long reviveHintValue)
		{
			return null;
		}
	}
}
