namespace Kiloo.GameCenter
{
	public class GameCenterReportAchievementsRequest : GameCenterRequest
	{
		public GameCenterPlugin.Achievement[] achievements { get; set; }

		public bool showsCompletionBanner { get; set; }

		public GameCenterReportAchievementsRequest(GameCenterPlugin.Achievement[] achievements, bool showsCompletionBanner)
		{
		}

		public GameCenterReportAchievementsRequest(GameCenterPlugin.Achievement achievement, bool showsCompletionBanner)
		{
		}

		public GameCenterReportAchievementsRequest(string identifier, float percentComplete, bool showsCompletionBanner)
		{
		}
	}
}
