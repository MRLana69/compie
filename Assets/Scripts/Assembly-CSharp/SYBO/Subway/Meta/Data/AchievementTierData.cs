using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class AchievementTierData
	{
		[Required]
		public int Goal;

		[Required]
		public RewardItemData Reward;
	}
}
