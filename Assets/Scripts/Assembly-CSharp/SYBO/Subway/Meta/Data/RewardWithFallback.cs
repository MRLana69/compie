using System;
using SYBO.Common;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class RewardWithFallback
	{
		[Required]
		public RewardItemData Reward;

		[IgnoreIfDefault]
		public RewardItemData FallbackReward;
	}
}
