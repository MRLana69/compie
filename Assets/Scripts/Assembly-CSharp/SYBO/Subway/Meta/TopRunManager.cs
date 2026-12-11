using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Services;

namespace SYBO.Subway.Meta
{
	public class TopRunManager : IChallengeProgressProvider
	{
		private const string FallbackCountry = "cz";

		private const int ExpirationBufferSeconds = 30;

		private readonly TimeSpan RequestRetryMinTime;

		public Action<string> OnCollectTopRunReward;

		[CompilerGenerated]
		private Action m_OnTopRunStatusChanged;

		private TopRunClaimedEvent _topRunClaimedEvent;

		private Log _logger;

		private DateTime _nextUpdate;

		private DateTime _lastCreateAttempt;

		private TopRunData TopRunData => null;

		public TopRunGroup ActiveTopRun { get; private set; }

		public TopRunStatus Status { get; private set; }

		public bool IsScoreShared => false;

		public string CurrentCountry => null;

		public event Action OnTopRunStatusChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Initialize()
		{
		}

		public void SetWantedCountry(string country)
		{
		}

		public Task<bool> FetchAndSetTournamentAsync(bool forceUpdate)
		{
			return null;
		}

		private Task<TournamentResponse> FetchTournamentAsync()
		{
			return null;
		}

		private Task<bool> SetTournamentAsync(TournamentResponse tournamentResponse)
		{
			return null;
		}

		private Task<TopRunGroup> CreateTournamentAsync()
		{
			return null;
		}

		private void CheckUnsubmittedScore(TopRunGroup group)
		{
		}

		public bool UpdateLocalChallengeProgress(RunSessionData runSessionData)
		{
			return false;
		}

		public bool ShouldSubmitProgress()
		{
			return false;
		}

		public bool ShouldUpdateTopRun()
		{
			return false;
		}

		public ChallengeScore[] PackChallengeProgressForSubmission()
		{
			return null;
		}

		public void OnProgressSubmitSuccess()
		{
		}

		public void OnProgressSubmitFailed()
		{
		}

		private TopRunGroupStatus GetGroupStatus(TopRunGroup group)
		{
			return TopRunGroupStatus.Default;
		}

		private void ProcessTopRunGroup(TopRunGroup group)
		{
		}

		private void SetActiveTopRunGroup(TopRunGroup group)
		{
		}

		public Task<TopRunResult> CollectTopRunReward()
		{
			return null;
		}

		public string GetBracketName(string bracketId)
		{
			return null;
		}

		private void SetStatus(TopRunStatus status)
		{
		}

		public void GetRunMilestone(List<Milestone> milestones, int currentScore)
		{
		}
	}
}
