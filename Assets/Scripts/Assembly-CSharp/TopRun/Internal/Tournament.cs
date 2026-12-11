using System;
using System.Collections.Generic;
using Kiloo.Common;

namespace TopRun.Internal
{
	internal class Tournament : ITournament
	{
		private struct Rank
		{
			public int numberOfPlayers;

			public int bestScore;
		}

		private struct Participant
		{
			public string publicKey;

			public int highScore;
		}

		private readonly ITournamentPlayerManager _tournamentPlayerManager;

		private readonly int _totalNumberOfPlayers;

		private readonly Rank[] _ranks;

		private readonly Participant[] _participants;

		public string id { get; private set; }

		public int sequenceId { get; private set; }

		public bool isFinished => false;

		public bool hasResult { get; private set; }

		public string country { get; private set; }

		public DateTime startTimeUTC { get; private set; }

		public DateTime officialEndTimeUTC => default;

		public DateTime endTimeUTC { get; private set; }

		public DateTime nextTournamentTimeUTC { get; private set; }

		public int rankCount => 0;

		public Tournament(JsonObject json, TimeSpan clientTimeOffset, string country, ITournamentPlayerManager tournamentPlayerManager)
		{
		}

		public int FindParticipantScoreByPublicKey(string publicKey)
		{
			return 0;
		}

		public int GetRankForScore(int score)
		{
			return 0;
		}

		public IEnumerable<IPlayer> GetPlayers()
		{
			return null;
		}

		public IEnumerable<IPlayer> GetPlayersForRank(int rank)
		{
			return null;
		}

		public int GetBestScoreForRank(int rank)
		{
			return 0;
		}

		public int GetNumberOfPlayersForRank(int rank)
		{
			return 0;
		}

		public int GetNumberOfPlayersForTournament()
		{
			return 0;
		}
	}
}
