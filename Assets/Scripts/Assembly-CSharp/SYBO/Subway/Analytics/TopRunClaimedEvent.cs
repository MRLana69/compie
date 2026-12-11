using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class TopRunClaimedEvent : AnalyticsDataEvent
	{
		private const string TopRunClaimed = "toprun_claimed";

		private const string WeekNumber = "week_no";

		private const string Country = "tournament_country";

		private const string Medal = "medal";

		private const string Rank = "rank";

		private const string Score = "score";

		private const string ScoreMultiplier = "score_multiplier";

		private const string Character = "character";

		private const string Board = "board";

		private const string ClaimType = "claim_type";

		public TopRunClaimedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(TopRunResult result, TournamentMetaPlayer myPlayerData)
		{
			return null;
		}
	}
}
