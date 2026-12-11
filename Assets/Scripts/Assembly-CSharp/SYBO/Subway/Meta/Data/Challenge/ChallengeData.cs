using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	public class ChallengeData
	{
		[JsonKey]
		[DataMember]
		public string Id;

		[EnumAsString]
		[DataMember]
		public ChallengeKind Kind;

		[DataMember]
		public string TargetCity;

		[DataMember]
		public string RelatedChallenge;

		[DataMember]
		public MilestoneDisplayData MilestoneDisplayData;

		[DataMember]
		public ChallengeSet[] SeasonChallengeSets;

		[DataMember]
		public string[] FallbackChallengesIds;

		private string _fallbackChallengesIdsKey;

		[DataMember]
		public MultiplierMapping[] MultiplierMapping;

		public string MatchmakingId;

		[Required]
		[DataMember]
		public bool ChallengeEnabled;

		[DataMember]
		public bool Default;

		[IgnoreIfDefault]
		[DataMember]
		public RequirementsCollection AccessRequirement;

		[DataMember]
		[IgnoreIfDefault]
		public RequirementsCollection VisibilityRequirement;

		[DataMember]
		public int SunsetPeriodInSeconds;

		[DataMember]
		public ChallengeUIData UI;

		[DataMember]
		[IgnoreIfDefault]
		public CurrencyConversionData CooldownSkipCost;

		public ChallengeSetEntry[] FallbackChallenges => null;

		public void GetRequirementsMultiplier(int scoreMultiplier, out float multiplier, out int roundingValue)
		{
			multiplier = default;
			roundingValue = default;
		}

		public ChallengeSetEntry GetChallengeEntryForDate(DateTime date, out DateTime startTime, out ChallengeSet challengeSet)
		{
			startTime = default;
			challengeSet = null;
			return null;
		}

		public ChallengeSet GetChallengeSetForDate(DateTime date)
		{
			return null;
		}

		private DateTime GetLatestChallengeSetEndDate()
		{
			return default;
		}

		private ChallengeSetEntry GetFallBackChallenge(DateTime date, out DateTime startTime)
		{
			startTime = default;
			return null;
		}

		public bool IsEnabled()
		{
			return false;
		}

		private bool VisibilityRequirementValidate()
		{
			return false;
		}
	}
}
