using SYBO.Common;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioDataEntry
	{
		public string Name;

		[IgnoreIfDefault]
		public long Value;

		public long Timestamp;
	}
}
