using SYBO.Subway.Analytics;

namespace SYBO.Subway.Meta.Analytics
{
	public class WordHuntCompletedDataEvent : AnalyticsDataEvent
	{
		private const string Word = "word";

		private const string ConsecutiveDays = "consecutive_days";

		public WordHuntCompletedDataEvent()
			: base(null)
		{
		}

		public WordHuntCompletedDataEvent Configure(string currentWord, int currentStreak, int currentRun, int runNumber)
		{
			return null;
		}
	}
}
