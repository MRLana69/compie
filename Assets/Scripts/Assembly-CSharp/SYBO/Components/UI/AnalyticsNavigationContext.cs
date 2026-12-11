namespace SYBO.Components.UI
{
	public class AnalyticsNavigationContext : NavigationContext
	{
		public string TrackingData;

		public AnalyticsNavigationContext(string viewConfigId)
			: base((ViewConfig)null)
		{
		}

		public static AnalyticsNavigationContext Build(string viewConfigId, string trackingData, StateInfo stateInfo)
		{
			return null;
		}
	}
}
