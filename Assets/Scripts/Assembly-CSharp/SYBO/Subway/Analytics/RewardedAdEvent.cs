namespace SYBO.Subway.Analytics
{
	public abstract class RewardedAdEvent : AnalyticsDataEvent
	{
		protected RewardedAdEvent(string name)
			: base(null)
		{
		}

		private string AppendDailyPlacementData(string placement, int totalVideosWatched, int fixedPrizesCount)
		{
			return null;
		}

		private string AppendRevivePlacementData(string placement, int videoNumber)
		{
			return null;
		}

		public void ConfigureAsDefault(string placement)
		{
		}

		public void ConfigureAsRevive(string placement)
		{
		}

		public void ConfigureAsDaily(string placement)
		{
		}
	}
}
