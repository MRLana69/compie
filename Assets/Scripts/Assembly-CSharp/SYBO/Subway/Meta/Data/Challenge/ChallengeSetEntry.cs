using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class ChallengeSetEntry : IJsonKey
	{
		[DataMember]
		[JsonKey]
		public string ID;

		[DataMember]
		public string EliteChallengeId;

		[DataMember]
		public string RuleSetId;

		[DataMember]
		[Required]
		[EnumAsString]
		public ChallengeSuccessParameter SuccessParameter;

		[DataMember]
		[Required]
		[EnumAsString]
		public ChallengeSuccessBehaviour SuccessBehaviour;

		[Required]
		public RewardTier[] RewardTiers;

		public int DurationHours;

		public int[] GroupRewardUnlockOffset;

		[DataMember]
		public ParticipationCost ParticipationCost;

		[DataMember]
		public RequirementsCollection ParticipationRequirement;

		public string JsonKey => null;

		public EliteChallenge EliteChallenge => null;

		public TimeSpan Duration => default;
	}
}
