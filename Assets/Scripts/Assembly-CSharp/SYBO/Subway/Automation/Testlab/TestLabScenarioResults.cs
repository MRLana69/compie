using System.Collections.Generic;
using SYBO.Common;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioResults
	{
		public string Name;

		public string ClientVersion;

		[IgnoreIfDefault]
		public string ClientBranch;

		[IgnoreIfDefault]
		public string GameDataVersion;

		[IgnoreIfDefault]
		public string InnerException;

		public List<TestLabScenarioDataEntry> LoadingStats;

		public void SortStats()
		{
		}

		private int SortByTimestamp(TestLabScenarioDataEntry x, TestLabScenarioDataEntry y)
		{
			return 0;
		}

		public void AddStat(string key, long value)
		{
		}

		public void AddAnalyticsEvent(string key)
		{
		}

		public void AddEvent(string key)
		{
		}
	}
}
