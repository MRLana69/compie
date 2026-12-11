using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Characters;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.Services;

namespace SYBO.Subway.Meta
{
	public class ChallengeManager : IChallengeProgressProvider
	{
		private const string NotEnoughMultiplier = "ui.challengeCity.challengeLocked";

		private const string MultiplierPack = "multiplier_pack";

		private const string WelcomePack = "chili_welcomepack_03";

		public const string DailyChallengeId = "dailyChallenge";

		[CompilerGenerated]
		private ChallengeAnalyticsEvent m_OnChallengeRewardUnlocked;

		[CompilerGenerated]
		private ChallengeAnalyticsEvent m_OnChallengeRewardCollected;

		[CompilerGenerated]
		private EliteChallengeJoinedAnalyticsEvent m_OnEliteChallengeJoined;

		[CompilerGenerated]
		private EliteChallengeClaimedAnalyticsEvent m_OnEliteChallengeRewardCollected;

		[CompilerGenerated]
		private Action<string, RewardState> m_OnChallengeUpdated;

		[CompilerGenerated]
		private Action<string, Currency> m_OnSkipCooldown;

		[CompilerGenerated]
		private Action<ChallengeInstanceData> m_OnClearChallenge;

		[CompilerGenerated]
		private Action<ChallengeInstanceData> m_OnChallengeGroupUpdated;

		[CompilerGenerated]
		private Action<ChallengeInstanceData> m_OnChallengeStartedFirstTime;

		[CompilerGenerated]
		private Action m_OnUpdateChallengeNotifications;

		[CompilerGenerated]
		private Action m_OnCurrentChallengeChanged;

		private Dictionary<string, ChallengeGroup> _challengeGroups;

		private ChallengeInstanceData _currentChallenge;

		private readonly Log _logger;

		private static readonly Type ChallengeColorSchemaType;

		public ChallengeProgressTracker ProgressTracker { get; }

		private bool IsScoreShared => false;

		private Dictionary<string, ChallengeInstanceData> ChallengeInstances => null;

		public ChallengeAccess Access { get; private set; }

		public ChallengeProgressSnapshot LastChallengeProgressSnapshot { get; private set; }

		public event ChallengeAnalyticsEvent OnChallengeRewardUnlocked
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

		public event ChallengeAnalyticsEvent OnChallengeRewardCollected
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

		public event EliteChallengeJoinedAnalyticsEvent OnEliteChallengeJoined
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

		public event EliteChallengeClaimedAnalyticsEvent OnEliteChallengeRewardCollected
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

		public event Action<string, RewardState> OnChallengeUpdated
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

		public event Action<string, Currency> OnSkipCooldown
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

		public event Action<ChallengeInstanceData> OnClearChallenge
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

		public event Action<ChallengeInstanceData> OnChallengeGroupUpdated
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

		public event Action<ChallengeInstanceData> OnChallengeStartedFirstTime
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

		public event Action OnUpdateChallengeNotifications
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

		public event Action OnCurrentChallengeChanged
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

		public void NotifyOnClearChallenge(ChallengeInstanceData instanceData)
		{
		}

		public void Initialize()
		{
		}

		private void HandleProfileLoaded(ProfileModel profile)
		{
		}

		private void HandleProfileMerged(ProfileModel profile)
		{
		}

		private void CheckProfileChallenges()
		{
		}

		private void HandleGameData()
		{
		}

		private bool BuildFromGameData()
		{
			return false;
		}

		private bool BuildChallengeAndRelatedFromGameData(string challengeId)
		{
			return false;
		}

		private bool BuildChallengeFromGameData(ChallengeData challengeData)
		{
			return false;
		}

		public int GetRoundedScoreRequirement(int baseRequirementScore, float multiplier, int rounding)
		{
			return 0;
		}

		public void DisableCurrentChallenge()
		{
		}

		public void SetCurrentChallengeFinish(RunSessionData runSessionData)
		{
		}

		public void SetCurrentChallenge(ChallengeInstanceData challengeInstance)
		{
		}

		public ChallengeInstanceData GetCurrentChallenge()
		{
			return null;
		}

		public ChallengeUIData GetChallengeUIData(string challengeId)
		{
			return null;
		}

		public bool HasCurrentChallenge()
		{
			return false;
		}

		public List<ChallengeInstanceData> GetActiveMainChallenges()
		{
			return null;
		}

		public List<ChallengeInstanceData> GetMainChallenges()
		{
			return null;
		}

		public List<ChallengeInstanceData> GetActiveChallenges()
		{
			return null;
		}

		public List<ChallengeInstanceData> GetAllChallenges()
		{
			return null;
		}

		public void SortChallenges(List<ChallengeInstanceData> challenges)
		{
		}

		private int CompareChallenges(ChallengeInstanceData challenge1, ChallengeInstanceData challenge2)
		{
			return 0;
		}

		public void SkipCooldown<T>(string challengeId, string itemId, Action<PurchaseEventData> purchaseCallback, bool alternativeCost) where T : RequirementSelectedItem
		{
		}

		public void SkipStage(Currency skipPrice, Action<PurchaseEventData> purchaseCallback)
		{
		}

		private bool HasPendingChallenge(string challengeId)
		{
			return false;
		}

		private bool HasPendingChallenge(ChallengeInstanceData challengeInstance)
		{
			return false;
		}

		private void MergeAllRequirements(ChallengeData challengeData, ChallengeSetEntry challengeSetEntry, out ChallengeRequirements allRequirements)
		{
			allRequirements = null;
		}

		public ChallengeInstanceData GetChallenge(string challengeId)
		{
			return null;
		}

		public bool TryGetChallenge(string challengeId, out ChallengeInstanceData challengeInstanceData)
		{
			challengeInstanceData = null;
			return false;
		}

		public List<ChallengeInstanceData> GetCurrentChallenges()
		{
			return null;
		}

		private List<ChallengeInstanceData> GetCurrentChallengesByKind(ChallengeKind kind)
		{
			return null;
		}

		public DateTime GetCurrentSetEndDate(string challengeId)
		{
			return default;
		}

		public List<RewardItemData> GetClaimAllRewards(ChallengeInstanceData challengeInstance)
		{
			return null;
		}

		public void RemoveIfNeeded(ChallengeInstanceData challengeInstance)
		{
		}

		private List<RewardItemData> GetFreeClaimableRewards(ChallengeInstanceData challengeInstance)
		{
			return null;
		}

		private List<RewardItemData> GetFreeClaimableRewards(ChallengeInstanceData challengeInstance, bool eliteTiers)
		{
			return null;
		}

		private List<RewardItemData> GetFreeClaimableRewards<T>(ChallengeInstanceData challengeInstance, IReadOnlyList<T> rewardList, bool eliteTiers) where T : RewardTierData
		{
			return null;
		}

		public RewardTierData GetTierFromInstance(ChallengeInstanceData challengeInstance, RewardTierData tierData)
		{
			return null;
		}

		public RewardItemData GetFinalStageReward(ChallengeInstanceData challengeInstance, out bool wasAvailable)
		{
			wasAvailable = default;
			return null;
		}

		public List<RewardItemData> ClaimReward(ChallengeInstanceData challengeInstance, RewardTierData rewardTier, int tierIndex, bool eliteTiers, int groupId = -1)
		{
			return null;
		}

		public void UpdateLastSeenScore(ChallengeInstanceData challenge, long score)
		{
		}

		public bool UpdateLocalChallengeProgress(RunSessionData runSessionData)
		{
			return false;
		}

		private bool UpdateChallengeInstanceProgress(string challengeId, ChallengeInstanceData challengeInstance, RunSessionData runSessionData)
		{
			return false;
		}

		private long ClampStageChallenge(ChallengeInstanceData challengeInstance, long newScore)
		{
			return 0L;
		}

		private long ScoreForRun(ChallengeSuccessParameter successParameter, RunSessionData runSessionData)
		{
			return 0L;
		}

		private bool UpdateChallengeInstance(ChallengeInstanceData challengeInstance, string challengeId, long newScore)
		{
			return false;
		}

		public void UpdateRewardStates(ChallengeInstanceData challengeInstance, string challengeId, long score)
		{
		}

		public bool ShouldSubmitProgress()
		{
			return false;
		}

		public Task<ChallengeGroup> FetchChallengeGroup(string challengeId, CancellationToken ctx)
		{
			return null;
		}

		private void UpdateNewChallengeNotification(bool newChallengeAvailable)
		{
		}

		public void RemoveNewChallengeNotifications()
		{
		}

		private Task<ChallengeGroup> ShowOrRequestCompetitorsAsync(string challengeId, ChallengeInstanceData challengeInstance, CancellationToken token)
		{
			return null;
		}

		private Task<ChallengeGroup> CreateChallengeGroupAsync(string challengeId, ChallengeInstanceData challengeInstance, CancellationToken token)
		{
			return null;
		}

		public ChallengeGroup GetChallengeGroup(string challengeId)
		{
			return null;
		}

		private Task<ChallengeResponse> RequestChallengeGroup(string challengeId)
		{
			return null;
		}

		private ChallengeGroup HandleGroupReceived(string challengeId, ChallengeGroup challengeGroup, ChallengeInstanceData challengeInstance)
		{
			return null;
		}

		public ChallengeMetaPlayer GetDummyMePlayer(ChallengeInstanceData challengeInstance)
		{
			return null;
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

		public string GetSubmissionChallengeId(string challengeId)
		{
			return null;
		}

		public bool HasUnclaimedExclusiveRewards(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public bool IsCompleteAndClaimed(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public int GetFirstUnclaimedOrReadyChallengeIndex()
		{
			return 0;
		}

		public bool HasAnyActiveChallenge()
		{
			return false;
		}

		public void GetRunMilestones(List<Milestone> milestones)
		{
		}

		private List<Milestone> GetChallengeMilestones(ChallengeInstanceData challengeInstance)
		{
			return null;
		}

		public void GetRunHints(List<RunHint> hints)
		{
		}

		private bool IsChallengeActive(ChallengeInstanceData challengeInstance)
		{
			return false;
		}

		public ChallengeInstanceData GetChallengeInTargetCity(string targetCity)
		{
			return null;
		}

		public bool ShouldShowChallengeFTUE(ChallengeInstanceData challengeInstance)
		{
			return false;
		}

		public void MarkChallengeFTUEAsSeen(ChallengeInstanceData challengeInstance)
		{
		}

		public bool IsAccessInTargetCityFree(string targetCity)
		{
			return false;
		}

		public AccessState GetAccessState(ChallengeInstanceData instanceData, string targetCity)
		{
			return AccessState.None;
		}

		public double GetAccessToTargetCityTimeLeft(string targetCity)
		{
			return 0.0;
		}

		public bool IsAccessGranted(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public void PurchaseChallengeAccess(ChallengeInstanceData challengeInstance, Currency payout, float durationHours)
		{
		}

		public void RefundAccessTransaction(ChallengeInstanceData challengeInstance, Currency payout)
		{
		}

		public bool NeedsToClaimPreviousChallenge(ChallengeInstanceData challengeInstance)
		{
			return false;
		}

		public List<ChallengeKindSetsMapping> GetChallengeKindActiveSetMapping(string targetCity)
		{
			return null;
		}

		public bool ShowNotificationsByChallenge(ChallengeInstanceData instance)
		{
			return false;
		}

		public bool IsRelatedChallenge(string challengeID, out ChallengeInstanceData parentChallenge)
		{
			parentChallenge = null;
			return false;
		}

		public bool IsRunning(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public double GetTimeLeftInChallenge(ChallengeInstanceData instanceData)
		{
			return 0.0;
		}

		private bool IsRelatedChallenge(ChallengeInstanceData challenge)
		{
			return false;
		}

		public void TestForOptionalMultiplier(RewardTierData tier)
		{
		}

		public void TakeProgressSnapshot()
		{
		}

		public bool IsChallengeItem(IItemData itemData)
		{
			return false;
		}

		public bool IsChallengeItem(IItemData itemData, out ChallengeInstanceData instanceData)
		{
			instanceData = null;
			return false;
		}

		public void JoinEliteChallenges(ChallengeInstanceData instanceData)
		{
		}

		public void TryUnlockEliteReward(ChallengeInstanceData instanceData)
		{
		}

		public EliteChallengeStatus GetEliteChallengeStatus(ChallengeInstanceData instanceData)
		{
			return EliteChallengeStatus.Ineligible;
		}

		private EliteChallengeStatus GetEliteChallengeEligibility(ChallengeInstanceData instanceData)
		{
			return EliteChallengeStatus.Ineligible;
		}

		public int GetRequiredEliteScore(ChallengeInstanceData instanceData)
		{
			return 0;
		}

		public string GetActiveBundleId()
		{
			return null;
		}

		private bool IsProductValidForBundle(string value)
		{
			return false;
		}

		public void MarkAdTierAsSeen(ChallengeInstanceData instanceData)
		{
		}

		public bool IncreaseChallengeGroup(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public bool IsChallengeRewardCharacter(string characterId, string outfit, out ChallengeInstanceData challengeInstance)
		{
			challengeInstance = null;
			return false;
		}

		public bool IsChallengeRewardBoard(string boardId, string upgradeId, out ChallengeInstanceData challengeInstance)
		{
			challengeInstance = null;
			return false;
		}

		private RewardItemData FindCharacterReward(CharacterOutfitIdentifier characterOutfit, out ChallengeInstanceData rewardChallenge)
		{
			rewardChallenge = null;
			return null;
		}

		public RewardItemData FindBoardReward(BoardUpgradeIdentifier boardUpgrade, out ChallengeInstanceData rewardChallenge)
		{
			rewardChallenge = null;
			return null;
		}

		public ChallengeInstanceData GetNextChallengeToShow()
		{
			return null;
		}

		private ChallengeInstanceData GetChallengeFromLastSeenPopup()
		{
			return null;
		}
	}
}
