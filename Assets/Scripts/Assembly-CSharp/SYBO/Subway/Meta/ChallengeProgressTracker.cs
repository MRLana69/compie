using System.Collections.Generic;
using System.Threading.Tasks;

namespace SYBO.Subway.Meta
{
	public class ChallengeProgressTracker
	{
		private List<IChallengeProgressProvider> _progressProviders;

		public void RegisterProgressProvider(IChallengeProgressProvider progressProvider)
		{
		}

		public Task SubmitChallengesProgress(RunSessionData runSessionData = null)
		{
			return null;
		}

		public Task SubmitLocalChallengeProgress(IChallengeProgressProvider provider)
		{
			return null;
		}
	}
}
