using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	public class SeasonHuntModelMigratorV1 : ModelMigrator<SeasonHuntModelV1, SeasonHuntModel>
	{
		protected override SeasonHuntModel MigrateInner(SeasonHuntModelV1 other)
		{
			return null;
		}

		public static void MigrateRewardsState(List<SeasonHuntRewardState> rewards, List<SeasonHuntRewardStateV1> otherRewards)
		{
		}
	}
}
