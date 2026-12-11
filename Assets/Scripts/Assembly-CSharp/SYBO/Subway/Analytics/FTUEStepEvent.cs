namespace SYBO.Subway.Analytics
{
	public class FTUEStepEvent : AnalyticsDataEvent
	{
		private const string Step = "step";

		public FTUEStepEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(FTUEStep step)
		{
			return null;
		}
	}
}
