using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class SeasonHuntSharedEvent : SharedFeatureBaseEvent
	{
		private const string SeasonHuntID = "seasonHunt";

		public static SharedFeatureBaseEvent AsClaim(SeasonHunt seasonHunt, int tierIndex, int runNumber)
		{
			return null;
		}

		public static SeasonHuntSharedEvent AsUnlock(SeasonHunt seasonHunt, int tierIndex, int runNumber, bool keyUnlocked)
		{
			return null;
		}

		private SeasonHuntSharedEvent(string name)
			: base(null)
		{
		}

		private static SharedFeatureClaimType GetClaimType()
		{
			return SharedFeatureClaimType.Default;
		}

		private static string GetUnlockType(bool keyUnlocked)
		{
			return null;
		}
	}
}
