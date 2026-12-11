using System;
using SYBO.Common;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class CreateChallengeGroupRequest
	{
		public int MatchMakingStartValue;

		[IgnoreIfDefault]
		public string GamedataHash;

		public string ChallengeID;

		public string MatchmakingId;
	}
}
