using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LeaderboardMetaPlayer : MetaPlayer
	{
		public long Highscore { get; set; }

		public override long GetScore()
		{
			return 0L;
		}
	}
}
