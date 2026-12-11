using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Characters;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Models.Challenge
{
	[Serializable]
	public class ChallengeModel : ModelBase
	{
		public const string FilePath = "generic_challenges.json";

		[DataMember]
		public Dictionary<string, ChallengeInstanceData> ChallengeInstances;

		[NonSerialized]
		public float WorldTourLastScrollPos;

		[NonSerialized]
		public DateTime WorldTourLastScrollTime;

		public override string Identifier => null;

		public override string FileName => null;

		public void MarkAsSeen(ChallengeInstanceData instance, bool seen)
		{
		}

		public void SetScore(ChallengeInstanceData instance, long score)
		{
		}

		public void SetScoreOverride(ChallengeInstanceData instance, long score)
		{
		}

		public void UpdateLastSeenScore(ChallengeInstanceData instance, long score)
		{
		}

		public void UpdateLastSeenGroupId(ChallengeInstanceData instance, int currentGroupId)
		{
		}

		public bool MarkAdTiersAsSeen(ChallengeInstanceData instance)
		{
			return false;
		}

		public bool SetChallengeAccess(ChallengeInstanceData instance, Currency payout, long timeExpiration)
		{
			return false;
		}

		public bool ResetAccessTransaction(ChallengeInstanceData challengeInstance)
		{
			return false;
		}

		public void SetRewardState(ChallengeInstanceData instance, RewardTierData rewardTier, RewardState newState)
		{
		}

		public void SetClaimedReward(ChallengeInstanceData instance, RewardTierData rewardTier, List<RewardItemData> rewards)
		{
		}

		public void UnlockEliteReward(ChallengeInstanceData instance, int tierIndex)
		{
		}

		public void ResetCooldownItem<T>(ChallengeInstanceData instance, string itemId) where T : RequirementSelectedItem
		{
		}

		public void PutItemOnCooldown<T>(ChallengeInstanceData instance, string itemId, DateTime cooldownStartTime) where T : RequirementSelectedItem
		{
		}

		public void RemoveChallenge(string challengeId)
		{
		}

		public bool JoinEliteChallenges(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public bool IncreaseGroup(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public bool SetAccessed(ChallengeInstanceData instanceData)
		{
			return false;
		}

		public void SetRewardsScore(ChallengeInstanceData instanceData, float requirementsMultiplier, int roundingValue)
		{
		}
	}
}
