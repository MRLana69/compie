using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class RewardTier
	{
		[Required]
		public int RequiredScore;

		public bool AdRequired;

		public int OptionalMultiplier;

		public int GroupId;

		public bool IsUnique;

		[Required]
		public RewardWithFallback[] Rewards;
	}
}
