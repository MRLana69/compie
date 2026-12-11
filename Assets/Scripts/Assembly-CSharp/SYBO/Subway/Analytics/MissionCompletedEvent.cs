using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class MissionCompletedEvent : AnalyticsDataEvent
	{
		private const string Target = "target";

		private const string Condition = "condition";

		private const string MissionSetNumber = "mission_set_no";

		private const string Completion = "completion";

		public MissionCompletedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(MissionTarget target, MissionCondition condition, int goal, int currentSet, MissionCompletion completionType)
		{
			return null;
		}
	}
}
