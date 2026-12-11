using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Data.Challenge;

namespace SYBO.Subway.Meta.Models.Challenge
{
	[Serializable]
	public class ChallengeInstanceData : IChallengeProgress, IRewardProgress
	{
		public const string DailyChallengeDefaultTitle = "ui.dailyChallenge.header_01";

		public const string DefaultCity = "default";

		[DataMember]
		public string ChallengeID;

		[DataMember]
		public string CurrentSetEntryID;

		[DataMember]
		public bool Default;

		[IgnoreIfDefault]
		[DataMember]
		public long CurrentScore;

		[IgnoreIfDefault]
		[DataMember]
		public long LastSeenScore;

		[DataMember]
		[IgnoreIfDefault]
		public int LastSeenGroupId;

		[DataMember]
		public DateTime StartDate;

		[DataMember]
		public DateTime EndDate;

		[DataMember]
		public int SunsetPeriodInSeconds;

		[IgnoreIfDefault]
		[DataMember]
		public int MultiplierOnStart;

		[DataMember]
		public EliteChallengeInstanceData EliteChallenge;

		[DataMember]
		public List<RewardTierData> RewardTiers;

		public int[] GroupRewardUnlockOffset;

		[DataMember]
		public float RequirementsMultiplier;

		[IgnoreIfDefault]
		[DataMember]
		public int RoundingValue;

		[DataMember]
		[IgnoreIfDefault]
		public ChallengeSuccessParameter SuccessParameter;

		[DataMember]
		[IgnoreIfDefault]
		public ChallengeSuccessBehaviour SuccessBehaviour;

		[DataMember]
		[IgnoreIfDefault]
		public string MatchmakingId;

		[DataMember]
		public string RuleSetId;

		[IgnoreIfDefault]
		[DataMember]
		public string RelatedChallenge;

		[DataMember]
		[IgnoreIfDefault]
		public long LastSubmittedScore;

		[DataMember]
		public double EndAccessTs;

		[DataMember]
		public ChallengeRequirements Requirements;

		[DataMember]
		public ChallengeKind Kind;

		[DataMember]
		[IgnoreIfDefault]
		public string TargetCity;

		[DataMember]
		[IgnoreIfDefault]
		public ParticipationCost ParticipationCost;

		[IgnoreIfDefault]
		[DataMember]
		public bool MarkAsSeen;

		[DataMember]
		[IgnoreIfDefault]
		public bool Accessed;

		[NonSerialized]
		public Currency PendingAccessTransaction;

		public long AbsoluteProgress => 0L;

		public bool HasUnclaimedReward => false;

		public TimeSlotData EntryTimeSlot { get; set; }

		public int PreviousRewardTarget => 0;

		public int NextRewardTarget => 0;

		public bool IsComplete => false;

		public bool IsCompleteAndClaimed()
		{
			return false;
		}

		public bool IsRunning(DateTime currentTime)
		{
			return false;
		}

		public int GetIndexOffset()
		{
			return 0;
		}

		public int GetIndexOffsetByGroup(int groupId)
		{
			return 0;
		}

		public int GetPrevGroupHighestRequirement(int groupId)
		{
			return 0;
		}

		public int GetGroupHighestRequirement(int groupId)
		{
			return 0;
		}

		public bool IsCurrentGroupCompleted()
		{
			return false;
		}

		public bool IsGroupCompleted(int groupId)
		{
			return false;
		}

		public bool HasCurrentGroupLockedRewards()
		{
			return false;
		}

		public bool HasGroupLockedRewards(int groupId)
		{
			return false;
		}

		public TimeSpan GetNextGroupRemainingTime(DateTime clientTime)
		{
			return default;
		}

		private TimeSpan GetGroupRemainingTime(int groupId, DateTime clientTime)
		{
			return default;
		}

		public bool IncreaseGroup()
		{
			return false;
		}

		public int GetHighestRequirement()
		{
			return 0;
		}

		public void SetLastSeenScoreFromRewards()
		{
		}

		public bool IsStagedChallenge()
		{
			return false;
		}

		public long GetCurrentStageScore()
		{
			return 0L;
		}

		public bool IsLastStage()
		{
			return false;
		}

		public int GetHighestGroupId()
		{
			return 0;
		}

		public void BuildTimeSlot()
		{
		}

		public bool SetScore(long score)
		{
			return false;
		}

		public List<RewardTierData> GetRewardTiers()
		{
			return null;
		}

		public List<RewardTierData> GetRewardTiersByGroup(int groupId)
		{
			return null;
		}

		public bool IsAllRewardsClaimedInGroup(int groupId)
		{
			return false;
		}

		public bool SetRewardState(RewardTierData rewardTier, RewardState newState)
		{
			return false;
		}

		public bool SetClaimedReward(RewardTierData rewardTier, List<RewardItemData> rewards)
		{
			return false;
		}

		public bool UnlockEliteReward(int tierIndex)
		{
			return false;
		}

		public bool HasClaimableRewards(int groupId)
		{
			return false;
		}

		public bool HasClaimableRewards()
		{
			return false;
		}

		public RewardTierData GetNextLockedRewardTier()
		{
			return null;
		}

		public List<RewardTierData> GetCurrentRewards()
		{
			return null;
		}

		public int GetTotalTiers()
		{
			return 0;
		}

		public List<int> GetUnclaimedExclusiveTierIndex()
		{
			return null;
		}

		public List<int> GetUnclaimedTierIndex()
		{
			return null;
		}

		public int GetLockedTierIndex()
		{
			return 0;
		}

		public bool HasNonAdsUnclaimedReward()
		{
			return false;
		}

		public bool HasUnclaimedExclusiveReward()
		{
			return false;
		}

		public bool HasUnclaimedEliteReward()
		{
			return false;
		}

		public int NumUnclaimedReward()
		{
			return 0;
		}

		public int NumClaimedReward()
		{
			return 0;
		}

		public bool CanRewardTierBeClaimed(int index)
		{
			return false;
		}

		public bool MarkAdTiersAsSeen()
		{
			return false;
		}

		public List<RewardTierData> GetLockedRewardTiers()
		{
			return null;
		}

		public bool SetChallengeAccess(Currency payout, long endTimeTs)
		{
			return false;
		}

		public void ResetPendingTransactions()
		{
		}

		public bool ResetAccessTransaction()
		{
			return false;
		}

		public double GetTimeLeftSeconds(long nowTime)
		{
			return 0.0;
		}

		public bool HasProgressRequirements()
		{
			return false;
		}

		public bool AccessRequirementsMet()
		{
			return false;
		}

		public bool ProgressRequirementsMet()
		{
			return false;
		}

		public void ForceExpire(DateTime nowTime)
		{
		}

		public bool HasJoinedEliteChallenge()
		{
			return false;
		}
	}
}
