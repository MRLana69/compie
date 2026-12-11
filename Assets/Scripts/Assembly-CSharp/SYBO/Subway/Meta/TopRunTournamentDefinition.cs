using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TopRunTournamentDefinition
	{
		public TopRunMatchmakingRules matchmaking;

		public Dictionary<string, long> bounds;

		public int Count => 0;

		public void Initialize()
		{
		}

		public long GetBracketEntryCondition(string bracketId, string[] sortedBracketIds)
		{
			return 0L;
		}

		public bool IsBracketInTournament(string bracketId)
		{
			return false;
		}

		public int GetBracketMaxUsers(string bracketId)
		{
			return 0;
		}
	}
}
