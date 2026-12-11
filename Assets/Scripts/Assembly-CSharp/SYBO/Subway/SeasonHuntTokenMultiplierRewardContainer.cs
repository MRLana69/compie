using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTokenMultiplierRewardContainer : BaseSeasonHuntTokenRewardContainer
	{
		[SerializeField]
		private string _productName;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string GetRewardText()
		{
			return null;
		}
	}
}
