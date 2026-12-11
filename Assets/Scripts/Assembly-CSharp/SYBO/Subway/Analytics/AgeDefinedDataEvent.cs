namespace SYBO.Subway.Analytics
{
	public class AgeDefinedDataEvent : AnalyticsDataEvent
	{
		private const string Age = "age";

		public AgeDefinedDataEvent()
			: base(null)
		{
		}

		public AgeDefinedDataEvent Configure(int age)
		{
			return null;
		}
	}
}
