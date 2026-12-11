using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class ActiveMissionsSnapshot
	{
		public int CurrentMissionSet;

		public List<MissionEntry> MissionEntries;

		public RewardItemData Reward;

		public ActiveMissionsSnapshot(List<MissionEntry> missionEntries, int missionSet, RewardItemData reward)
		{
		}
	}
}
