using SYBO.Subway.Meta;

namespace SYBO.Subway.Analytics
{
	public class MissionsSharedEvent : SharedFeatureBaseEvent
	{
		private const string FeatureId = "mission";

		public static SharedFeatureBaseEvent AsClaim(MissionEntry mission, int setIndex, int tierCount, SharedFeaturePlacementType placement, int runNumber)
		{
			return null;
		}

		public static SharedFeatureBaseEvent AsUnlock(MissionEntry mission, int setIndex, int tierCount, int runNumber)
		{
			return null;
		}

		private MissionsSharedEvent(string name)
			: base(null)
		{
		}
	}
}
