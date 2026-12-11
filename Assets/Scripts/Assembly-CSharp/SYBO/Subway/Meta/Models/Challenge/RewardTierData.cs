using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Models.Challenge
{
	[Serializable]
	public class RewardTierData
	{
		[IgnoreIfDefault]
		[DataMember]
		public RewardState State;

		[DataMember]
		[IgnoreIfDefault]
		public int RequiredScore;

		[DataMember]
		[IgnoreIfDefault]
		public int OriginalRequiredScore;

		[DataMember]
		[IgnoreIfDefault]
		public bool AdRequired;

		[DataMember]
		[IgnoreIfDefault]
		public int OptionalMultiplier;

		[IgnoreIfDefault]
		[DataMember]
		public bool ClaimedWithOptionalMultiplier;

		[DataMember]
		[IgnoreIfDefault]
		public int GroupId;

		[DataMember]
		public List<RewardWithFallback> Rewards;

		[DataMember]
		public bool IsUnique;

		public bool MustWatchAdToClaim => false;

		public bool HasOptionalAd => false;

		public bool Equals(RewardTierData tierData)
		{
			return false;
		}

		public bool IsUnclaimed()
		{
			return false;
		}

		public bool IsUnclaimedExclusive()
		{
			return false;
		}

		public bool IsNonAdsUnclaimed()
		{
			return false;
		}

		public bool IsClaimed()
		{
			return false;
		}

		public bool IsGroup(int groupId)
		{
			return false;
		}

		public void ApplyOptionalMultiplier()
		{
		}

		public bool SetClaimedRewards(List<RewardItemData> rewards)
		{
			return false;
		}
	}
}
