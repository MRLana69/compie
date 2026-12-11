using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TopRunGroup
	{
		public int week;

		public int pastWeek;

		public DateTime start;

		public DateTime end;

		public string tournamentId;

		public string currentTournamentId;

		public TopRunBracketDefinitions brackets;

		public Dictionary<string, RewardItemData[]> rewards;

		public List<TournamentMetaPlayer> players;

		private string[] _sortedPastBracketIds;

		private string[] _sortedBracketIds;

		public bool HasExpired => false;

		public TimeSpan TimeLeft => default;

		public TournamentMetaPlayer Me { get; set; }

		public bool ShouldUpdateRemoteScore { get; set; }

		public string[] SortedBracketIds => null;

		public void Initialize(TopRunBracketData[] bracketsData)
		{
		}

		public void ReevaluateBrackets()
		{
		}

		public void EvaluatePastBrackets()
		{
		}

		private void EvaluateBrackets(List<TournamentMetaPlayer> sortedPlayers, string[] sortedBrackets, TopRunTournamentDefinition bracketDefinition, Func<TournamentMetaPlayer, long> getScoreFunction, Action<TournamentMetaPlayer, string> setBracketAction)
		{
		}

		public void SortPlayersByScore()
		{
		}

		private void SortPlayersByPastScore(List<TournamentMetaPlayer> playerList)
		{
		}

		public void SortPlayersByUid()
		{
		}

		public TournamentMetaPlayer GetNextMilestone(long runScore)
		{
			return null;
		}

		public bool TryGetBracketRewards(string bracketId, out RewardItemData[] bracketRewards)
		{
			bracketRewards = null;
			return false;
		}

		public long GetCurrentBracketEntryCondition(string bracketId)
		{
			return 0L;
		}

		public int GetCurrentBracketMaxUsers(string bracketId)
		{
			return 0;
		}

		public bool IsDateWithinTournament(DateTime dateTime)
		{
			return false;
		}
	}
}
