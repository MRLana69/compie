using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class PowerupRewardContainer : ModularRewardContainer
	{
		[SerializeField]
		protected ImageLoader _iconLoader;

		private RewardItemData _reward;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string GetRewardName()
		{
			return null;
		}

		public override void Cleanup()
		{
		}
	}
}
