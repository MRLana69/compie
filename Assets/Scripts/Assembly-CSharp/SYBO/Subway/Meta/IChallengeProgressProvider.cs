using SYBO.Subway.Services;

namespace SYBO.Subway.Meta
{
	public interface IChallengeProgressProvider
	{
		bool UpdateLocalChallengeProgress(RunSessionData runSessionData);

		bool ShouldSubmitProgress();

		ChallengeScore[] PackChallengeProgressForSubmission();

		void OnProgressSubmitSuccess();

		void OnProgressSubmitFailed();
	}
}
