using System.Collections.Generic;
using SYBO.Subway.Analytics;

namespace SYBO.Subway.Meta.Analytics
{
	public class SessionAdsTotalCountDataEvent : AnalyticsDataEvent
	{
		private const string RewardedAdKey = "rewarded_video";

		private const string InterstitialKey = "interstitial";

		private SessionAdsTotalCountDataEvent()
			: base(null)
		{
		}

		private static void TryToExtract(List<SessionAdDataGroup> output, List<SessionAdDataGroup> list)
		{
		}

		public static List<SessionAdsTotalCountDataEvent> Split(SessionData data)
		{
			return null;
		}
	}
}
