namespace SYBO.Subway.Analytics
{
	public class RewardedAdServedEvent : RewardedAdEvent
	{
		private const string Completed = "completed";

		public RewardedAdServedEvent()
			: base(null)
		{
		}

		public void ConfigureGeneric(bool completed, string screen)
		{
		}
	}
}
