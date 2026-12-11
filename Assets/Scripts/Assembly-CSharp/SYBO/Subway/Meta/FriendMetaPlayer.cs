using System;
using SYBO.Subway.Services;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class FriendMetaPlayer : LeaderboardMetaPlayer
	{
		public int Runs { get; set; }

		public long LastClaimedRuns { get; set; }

		public long RunsSinceLastCollect => 0L;

		public void SetMetrics(FriendMetrics metrics)
		{
		}

		public bool IsReadyToCollect(int runsNeeded)
		{
			return false;
		}
	}
}
