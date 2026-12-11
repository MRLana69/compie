namespace SYBO.Subway.Analytics
{
	public class RunFinishedEvent : AnalyticsDataEvent
	{
		private const string RunTime = "run_time";

		private const string EndReason = "end_reason";

		private const string HoverboardsUsed = "hoverboards_used";

		private const string HoverboardHits = "hoverboard_hits";

		private const string HeadstartsUsed = "headstarts_used";

		private const string ScoreBoostersUsed = "score_boosters_used";

		private const string CoinsCollected = "coins_collected";

		private const string KeysCollected = "keys_collected";

		private const string BoxesCollected = "boxes_collected";

		private const string TokenCollected = "tokens_collected";

		private const string Score = "score";

		private const string LettersCollected = "letters_collected";

		private const string DoubleCoin = "double_coin";

		private const string Stumbles = "stumbles";

		private const string RunSpeed = "run_speed";

		private const string AvgFps = "avg_fps";

		private const string ChallengeSetsActive = "challenge_sets_active";

		public RunFinishedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(RunEndedReason endedReason, RunStats runStats)
		{
			return null;
		}
	}
}
