namespace SYBO.Subway.Analytics
{
	public class AchievementCollectedEvent : AnalyticsDataEvent
	{
		private const string KeysCollected = "keys_collected";

		private const string Type = "type";

		private const string Tier = "tier";

		public AchievementCollectedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string type, int goal, int currentTier, int nextValue)
		{
			return null;
		}
	}
}
