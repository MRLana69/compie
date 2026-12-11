using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Models.Calendar
{
	[Serializable]
	public class CalendarInstanceData
	{
		[DataMember]
		public string CalendarID;

		[DataMember]
		public DateTime StartTime;

		[DataMember]
		public DateTime EndTime;

		[DataMember]
		public int SunsetPeriodInSeconds;

		[DataMember]
		public CalendarType Type;

		[DataMember]
		public CalendarClaimBehaviour ClaimBehaviour;

		[DataMember]
		public bool ShowRealDate;

		[DataMember]
		public RequirementsCollection VisibilityRequirement;

		[DataMember]
		public CalendarUI UIData;

		[DataMember]
		public int WatchedAdsCount;

		[DataMember]
		public bool MarkAsSeen;

		[DataMember]
		public List<CalendarRewardStateData> DailyRewardStates;

		[DataMember]
		public RewardItemData MegaReward;

		[DataMember]
		public CalendarRewardStatus MegaRewardStatus;

		[DataMember]
		public int TotalClaimsToUnlockMegaReward;

		[DataMember]
		public bool ExpirationUnlockMegaReward;

		public DateTime DeactivationDate => default;

		public int TotalRegularRewardsClaimed => 0;

		public bool ShouldDeactivate(DateTime time)
		{
			return false;
		}

		public bool StartedInThePast(DateTime time)
		{
			return false;
		}

		public bool HasUnclaimedMegaReward()
		{
			return false;
		}

		private bool HasUnclaimedRewards()
		{
			return false;
		}

		public bool IsActive(DateTime time)
		{
			return false;
		}

		private bool HasUnclaimedRegularRewards()
		{
			return false;
		}

		private List<CalendarRewardStateData> GetClaimedRegularRewards()
		{
			return null;
		}

		public bool IsMegaRewardUnlocked(DateTime time)
		{
			return false;
		}

		public bool CanCollectMegaReward()
		{
			return false;
		}

		public bool SetRegularRewardStatus(int dayIndex, CalendarRewardStatus status)
		{
			return false;
		}

		public bool SetMegaRewardStatus(CalendarRewardStatus status)
		{
			return false;
		}

		public bool IsCompleted()
		{
			return false;
		}
	}
}
