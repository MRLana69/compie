namespace SYBO.Subway.Analytics
{
	public class PromoCodeRedeemedEvent : AnalyticsDataEvent
	{
		private const string PromoCode = "promocode";

		public PromoCodeRedeemedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string promoCode)
		{
			return null;
		}
	}
}
