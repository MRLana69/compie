using System;
using System.Collections.Generic;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class SubmitChallengeScoresRequest
	{
		public List<ChallengeScore> Scores;
	}
}
