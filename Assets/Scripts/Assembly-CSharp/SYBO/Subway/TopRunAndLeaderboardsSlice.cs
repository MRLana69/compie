using UnityEngine;

namespace SYBO.Subway
{
	public class TopRunAndLeaderboardsSlice : TabbedSlice
	{
		[SerializeField]
		private TopRunPanel _topRunPanel;

		[SerializeField]
		private LeaderboardsPanel _leaderboardsPanel;

		public override void UpdateContext()
		{
		}
	}
}
