using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class NonConsumableRewardContainer2D : ModularRewardContainer
	{
		[SerializeField]
		protected ImageLoader _iconLoader;

		private string _rewardID;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string GetPreviewFileName()
		{
			return null;
		}
	}
}
