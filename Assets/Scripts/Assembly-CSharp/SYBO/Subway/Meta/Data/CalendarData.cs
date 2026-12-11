using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CalendarData
	{
		[Required]
		[DataMember]
		public string ID;

		[DataMember]
		[IgnoreIfDefault]
		public bool Enabled;

		[Required]
		[DataMember]
		public DateTime StartTime;

		[Required]
		[DataMember]
		public int DurationDays;

		[DataMember]
		[IgnoreIfDefault]
		public int SunsetPeriodInSeconds;

		[DataMember]
		public DateTime CutoffDate;

		[Required]
		[EnumAsString]
		[DataMember]
		public CalendarType Type;

		[DataMember]
		[EnumAsString]
		public CalendarClaimBehaviour ClaimBehaviour;

		[DataMember]
		public int AdsClaimCap;

		[DataMember]
		public bool ShowRealDate;

		[DataMember]
		public RequirementsCollection VisibilityRequirement;

		[DataMember]
		public string LootTableId;

		[DataMember]
		public CalendarRewardDayData[] RewardDays;

		[DataMember]
		public MegaReward MegaReward;

		[DataMember]
		public CalendarUI UIData;

		[Required]
		[DataMember]
		public Currency PastRewardClaimCost;

		[DataMember]
		[Required]
		public Currency PastRewardAdsCost;

		public DateTime LocalStartTime => default;
	}
}
