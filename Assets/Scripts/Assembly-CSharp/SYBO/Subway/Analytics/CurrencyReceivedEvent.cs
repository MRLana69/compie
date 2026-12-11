using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class CurrencyReceivedEvent : AnalyticsDataEvent
	{
		public CurrencyReceivedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(CurrencyType currency, int amount, RewardOrigin source, int ownedTotal)
		{
			return null;
		}
	}
}
