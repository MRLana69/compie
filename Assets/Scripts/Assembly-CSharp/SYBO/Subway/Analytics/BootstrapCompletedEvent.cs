namespace SYBO.Subway.Analytics
{
	public class BootstrapCompletedEvent : AnalyticsDataEvent
	{
		private const string LoadingTime = "loading_time";

		private const string Online = "online";

		private const string SequenceID = "sequence_id";

		private const string RegionKey = "region";

		private const string ConsentKey = "consent";

		private const string AttKey = "att";

		private const string AgeKey = "age";

		public BootstrapCompletedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string sequenceId, string consent, int att, int age, string region, bool isOnline, long loadingTime)
		{
			return null;
		}
	}
}
