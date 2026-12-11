namespace SYBO.Subway.Analytics
{
	public class GameStartedEvent : AnalyticsDataEvent
	{
		private const string Character = "character";

		private const string CharacterOutfit = "character_outfit";

		private const string Board = "board";

		private const string BoardAbility = "board_ability";

		private const string ScoreMultiplier = "score_multiplier";

		private const string AdditionalScoreMultipliers = "additional_score_multipliers";

		private const string ChallengeSetsActive = "challenge_sets_active";

		public GameStartedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(HoverboardSystem hoverboardSystem, RunStats runStats)
		{
			return null;
		}
	}
}
