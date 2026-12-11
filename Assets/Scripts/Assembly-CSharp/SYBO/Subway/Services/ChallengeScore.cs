using System;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class ChallengeScore : BaseMetaPlayer
	{
		public string TournamentId;

		public long MatchmakingValue;
	}
}
