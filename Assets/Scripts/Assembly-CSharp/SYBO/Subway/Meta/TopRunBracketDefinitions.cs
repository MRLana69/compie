using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TopRunBracketDefinitions
	{
		public TopRunTournamentDefinition past;

		public TopRunTournamentDefinition current;

		public int CurrentCount => 0;

		public int PastCount => 0;

		public void Initialize()
		{
		}

		public long GetCurrentBracketEntryCondition(string bracketId, string[] sortedBracketIds)
		{
			return 0L;
		}

		public long GetPastBracketEntryCondition(string bracketId, string[] sortedBracketIds)
		{
			return 0L;
		}

		public bool IsBracketInCurrentTournament(string bracketId)
		{
			return false;
		}

		public bool IsBracketInPastTournament(string bracketId)
		{
			return false;
		}

		public int GetCurrentBracketMaxUsers(string bracketId)
		{
			return 0;
		}

		public int GetPastBracketMaxUsers(string bracketId)
		{
			return 0;
		}
	}
}
