using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class ChallengesService : AppServiceBase
	{
		public ChallengesService()
			: base(null)
		{
		}

		public Task<ChallengeResponse> CreateChallengeGroup(CreateChallengeGroupRequest request)
		{
			return null;
		}

		public Task<ChallengeResponse> GetChallengeGroup(string challengeID)
		{
			return null;
		}

		public Task<BaseResponse> SubmitNewHighScores(SubmitChallengeScoresRequest request)
		{
			return null;
		}
	}
}
