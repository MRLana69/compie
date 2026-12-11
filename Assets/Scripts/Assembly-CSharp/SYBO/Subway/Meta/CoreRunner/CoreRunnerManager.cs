using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Subway.Analytics;

namespace SYBO.Subway.Meta.CoreRunner
{
	public class CoreRunnerManager
	{
		public bool IsInActiveRun;

		public bool IsRunPaused;

		public RunSessionData RunSessionData;

		public CoreRunMultiplier RunMultiplier;

		public ActiveGameModifiers ActiveModifiers;

		public RunHintsManager RunHints;

		public RunPerformanceTracker PerformanceTracker;

		private bool _runScoringShown;

		[CompilerGenerated]
		private Action<Milestone> m_OnMilestoneCompleted;

		[CompilerGenerated]
		private Action m_OnRunStarted;

		[CompilerGenerated]
		private Action m_OnRunEnded;

		[CompilerGenerated]
		private Action<bool> m_OnHoverboardActivated;

		[CompilerGenerated]
		private Action<bool> m_OnScoringShownUpdated;

		[CompilerGenerated]
		private Action<int> m_OnRevivedWithKeys;

		[CompilerGenerated]
		private Action<ReviveChoiceInfo, bool> m_OnReviveChoiceMade;

		private UserStatsModel _statsModel;

		private WalletOnRunModel _walletOnRun;

		private TutorialModel _tutorialModel;

		private AnalyticsHelper _analyticsHelper;

		private List<HoverboardPowerEffect> _activeHoverboards;

		private Dictionary<string, List<MilestoneProvider>> _milestones;

		private readonly FTUEStepEvent _ftueStepAnalyticsEvent;

		private readonly GameEndedEvent _gameEndedEvent;

		public bool RunScoringShown
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public event Action<Milestone> OnMilestoneCompleted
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

		public event Action OnRunStarted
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

		public event Action OnRunEnded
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

		public event Action<bool> OnHoverboardActivated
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

		public event Action<bool> OnScoringShownUpdated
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

		public event Action<int> OnRevivedWithKeys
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

		public event Action<ReviveChoiceInfo, bool> OnReviveChoiceMade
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

		private void OnProfileLoaded(ProfileModel obj)
		{
		}

		private void OnProfileMerged(ProfileModel obj)
		{
		}

		private void OnUpgradesChanged()
		{
		}

		public void StartRun()
		{
		}

		public void TransferRunWallet()
		{
		}

		public bool IsBoosterAllowed(CurrencyType boosterType)
		{
			return false;
		}

		public void Update(float deltaTime)
		{
		}

		public void CancelRun()
		{
		}

		public void FinishRun()
		{
		}

		private void PostLeaderboards()
		{
		}

		private Task<bool> PostMetricsAsync()
		{
			return null;
		}

		public void ConsumeBooster(CurrencyType boosterType)
		{
		}

		public int GetAvailableKeysForUse()
		{
			return 0;
		}

		public void ConsumeKeys(int keys)
		{
		}

		public void ReviveWithKeys(int cost)
		{
		}

		public void MakeReviveChoice(ReviveChoiceInfo reviveChoiceInfo, bool actualRevive)
		{
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public MilestoneProvider GetNextMilestone()
		{
			return null;
		}

		public MilestoneProvider GetNextMilestone(string groupId)
		{
			return null;
		}

		public void HandleMilestoneCompleted(Milestone milestone)
		{
		}

		public void ActivateHoverboard(HoverboardPowerEffect effect, bool active)
		{
		}

		private void InitializeHints()
		{
		}

		private void BuildMilestones()
		{
		}

		private void CleanupMilestones()
		{
		}

		private int SortByScore(Milestone m1, Milestone m2)
		{
			return 0;
		}
	}
}
