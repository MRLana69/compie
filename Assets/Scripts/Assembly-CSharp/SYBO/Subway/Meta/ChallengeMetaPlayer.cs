using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ChallengeMetaPlayer : MetaPlayer
	{
		public int MatchmakingValue;

		public long Score { get; private set; }

		public void CacheScore()
		{
		}

		public override void SetScore(long score)
		{
		}
	}
}
