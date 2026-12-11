using System;
using SYBO.Common;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class TournamentRequest
	{
		public string tournamentId;

		[IgnoreIfDefault]
		public string gamedataHash;
	}
}
