using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class GlobalFallbackReward
	{
		[Required]
		[EnumAsString]
		public GlobalFallbackRewardType Type;

		[Required]
		public float Amount;

		[Required]
		public RewardItemData Reward;
	}
}
