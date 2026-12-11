using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ChallengeGroup
	{
		private static readonly TimeSpan GroupUpdateMinTime;

		public DateTime Start;

		public DateTime End;

		public List<ChallengeMetaPlayer> Players;

		public DateTime FetchTime;

		public ChallengeMetaPlayer Me { get; set; }

		public bool HasExpired(DateTime now)
		{
			return false;
		}

		public bool NeedsRefresh(DateTime now)
		{
			return false;
		}

		public bool HasCachedUsers()
		{
			return false;
		}
	}
}
