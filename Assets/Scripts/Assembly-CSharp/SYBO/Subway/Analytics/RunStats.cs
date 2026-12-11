namespace SYBO.Subway.Analytics
{
	public class RunStats
	{
		public int RunNumber;

		public int TotalKeyRevives;

		public int TotalAdRevives;

		public string ChallengeSetsActive;

		public RunStatsGroup CurrentRunStats;

		public RunStatsGroup TotalRunStats;

		public void StartNewRun()
		{
		}

		public void Reset()
		{
		}
	}
}
