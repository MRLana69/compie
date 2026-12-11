using System.Collections.Generic;

namespace Missions
{
	public static class AwardsData
	{
		private const string ICON_NAME_DIAMOND = "icon_gemstone";

		private const string ICON_NAME_GOLDBAR = "icon_goldbar";

		private const string ICON_NAME_CLOCK = "icon_classyclock";

		private const string ICON_NAME_DOLLAR = "icon_dollarchain";

		private const string ICON_NAME_SKULL = "icon_paperweight";

		private const string ICON_NAME_HEADPHONES = "icon_headphones";

		private const string ICON_NAME_PLATINUMRECORD = "icon_record";

		private const string ICON_NAME_CASSETTE = "icon_cassettetape";

		private static List<AwardId> awardOrder;

		private static AwardStaticData[] awards { get; set; }

		static AwardsData()
		{
		}

		public static AwardStaticData[] GetAwardStaticDataList()
		{
			return null;
		}

		private static AwardStaticData GetAwardStaticDataItem(int index)
		{
			return null;
		}

		public static void ResetWordyWeekendChallengeOneWeekend()
		{
		}
	}
}
