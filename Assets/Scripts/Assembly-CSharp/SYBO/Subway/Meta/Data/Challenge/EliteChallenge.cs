using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class EliteChallenge : IJsonKey
	{
		[JsonKey]
		[Required]
		[DataMember]
		public string Id;

		[DataMember]
		[Required]
		public string ReviveHint;

		[DataMember]
		public MilestoneDisplayData MilestoneDisplayData;

		[Required]
		[EnumAsString]
		[DataMember]
		public EliteChallengeUnlockType UnlockingType;

		[Required]
		[DataMember]
		public int UnlockingValue;

		[Required]
		[DataMember]
		public int RequiredScoreRounding;

		[Required]
		[DataMember]
		public float RequiredScoreMultiplierMin;

		[DataMember]
		[Required]
		public float RequiredScoreMultiplierMax;

		[Required]
		[DataMember]
		public EliteRewardTier[] Tiers;

		public string JsonKey => null;
	}
}
